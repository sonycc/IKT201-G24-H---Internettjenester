using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using scrumfin.Data;
using scrumfin.Models;
using System.Linq;
using System.Threading.Tasks;

namespace scrumfin.Controllers
{
    public class SparingController : Controller
    {
        private readonly ILogger<SparingController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ScrumfinUser> _um;

        public SparingController(ILogger<SparingController> logger, ApplicationDbContext db, UserManager<ScrumfinUser> um)
        {
            _logger = logger;
            _db = db;
            _um = um;
        }

        // GET: /Sparing/Index
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var user = await _um.Users
                .Include(u => u.Savings)
                .ThenInclude(s => s.SavingsGoals)
                .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            if (user == null)
            {
                _logger.LogWarning("Bruker ikke funnet for {UserName}", User.Identity.Name);
                return NotFound("User not found.");
            }

            _logger.LogInformation("Hentet sparingsavtaler for {UserName}", User.Identity.Name);
            return View("/Views/Sparing/Index.cshtml", user);
        }

        // GET: /Sparing/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            _logger.LogInformation("Henter detaljer for sparingsavtale med ID: {Id}", id);
            var sparing = _db.Savings.FirstOrDefault(s => s.Id == id);

            if (sparing == null)
            {
                _logger.LogWarning("Ingen sparingsavtale funnet for ID: {Id}", id);
                return NotFound(new { message = "Sparingsavtale ikke funnet" });
            }

            _logger.LogInformation("Fant sparingsavtale: {@Sparing}", sparing);
            return Json(new { id = sparing.Id, navn = sparing.Expense, belop = sparing.CostOfExpense });
        }

        // GET: /Sparing/Create
        public IActionResult Create()
        {
            return View("/Views/Sparing/Create.cshtml");
        }

        // POST: /Sparing/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Saving saving)
        {
            if (ModelState.IsValid)
            {
                _db.Savings.Add(saving);
                _db.SaveChanges();
                _logger.LogInformation("Opprettet ny sparingsavtale: {@Saving}", saving);
                return RedirectToAction("Index");
            }

            _logger.LogWarning("ModelState er ugyldig ved oppretting av sparingsavtale: {Errors}",
                ModelState.Values.SelectMany(v => v.Errors));
            return View("/Views/Sparing/Create.cshtml", saving);
        }

        // GET: /Sparing/CreateGoal
        public IActionResult CreateGoal()
        {
            var savingsList = _db.Savings.ToList();
            var viewModel = new CreateGoalViewModel
            {
                SavingsList = new SelectList(savingsList, "Id", "Expense")
            };
            return View("/Views/Sparing/CreateGoal.cshtml", viewModel);
        }

        // POST: /Sparing/CreateGoal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateGoal(CreateGoalViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var newGoal = new SavingsGoal
                {
                    GoalType = viewModel.Goal.GoalType,
                    TargetAmount = viewModel.Goal.TargetAmount,
                    TargetDate = viewModel.Goal.TargetDate,
                    SavingId = viewModel.Goal.SavingId
                };

                _db.SavingsGoals.Add(newGoal);
                _db.SaveChanges();
                _logger.LogInformation("Opprettet nytt mål: {@SavingsGoal}", newGoal);
                return RedirectToAction("Index");
            }

            _logger.LogWarning("ModelState er ugyldig ved oppretting av mål: {Errors}",
                ModelState.Values.SelectMany(v => v.Errors));
            var savingsList = _db.Savings.ToList();
            viewModel.SavingsList = new SelectList(savingsList, "Id", "Expense");
            return View("/Views/Sparing/CreateGoal.cshtml", viewModel);
        }

        // POST: /Sparing/Edit
        [HttpPost]
        public IActionResult Edit([FromBody] Saving saving)
        {
            if (saving == null)
            {
                _logger.LogError("Mottatt null-objekt i Edit-metoden.");
                return BadRequest(new { message = "Ugyldige data mottatt." });
            }

            _logger.LogInformation("Oppdaterer sparingsavtale med data: {@Saving}", saving);

            if (ModelState.IsValid)
            {
                var existingSaving = _db.Savings.FirstOrDefault(s => s.Id == saving.Id);

                if (existingSaving == null)
                {
                    _logger.LogWarning("Sparingsavtale med ID {Id} ble ikke funnet.", saving.Id);
                    return NotFound(new { message = "Sparingsavtale ikke funnet." });
                }

                existingSaving.Expense = saving.Expense;
                existingSaving.CostOfExpense = saving.CostOfExpense;

                _db.Savings.Update(existingSaving);

                try
                {
                    _db.SaveChanges();
                    _logger.LogInformation("Sparingsavtale oppdatert: {@Saving}", existingSaving);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Feil oppstod under oppdatering av sparingsavtale.");
                    return StatusCode(500, new { message = "Kunne ikke lagre endringer. Intern feil." });
                }
            }

            _logger.LogWarning("ModelState er ugyldig ved oppdatering: {Errors}",
                ModelState.Values.SelectMany(v => v.Errors));
            return BadRequest(new { message = "Validering feilet." });
        }

        // GET: /Sparing/Delete/5
        public IActionResult Delete(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                _logger.LogWarning("Ingen sparingsavtale funnet for sletting med ID: {Id}", id);
                return NotFound();
            }

            return View("/Views/Sparing/Delete.cshtml", saving);
        }

        // POST: /Sparing/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                _logger.LogWarning("Ingen sparingsavtale funnet for sletting med ID: {Id}", id);
                return NotFound();
            }

            _db.Savings.Remove(saving);
            _db.SaveChanges();
            _logger.LogInformation("Slettet sparingsavtale med ID: {Id}", id);
            return RedirectToAction("Index");
        }
    }
}