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
                _logger.LogWarning("User not found for {UserName}", User.Identity.Name);
                return NotFound("User not found.");
            }

            _logger.LogInformation("Fetched savings for user {UserName}", User.Identity.Name);
            return View("/Views/Sparing/Index.cshtml", user);
        }

        // GET: /Sparing/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            _logger.LogInformation("Fetching details for saving ID: {Id}", id);
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);

            if (saving == null)
            {
                _logger.LogWarning("No saving found for ID: {Id}", id);
                return NotFound(new { message = "Saving not found" });
            }

            _logger.LogInformation("Found saving: {@Saving}", saving);
            return Json(new { id = saving.Id, navn = saving.Expense, belop = saving.CostOfExpense });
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
                _logger.LogInformation("Created new saving: {@Saving}", saving);
                return RedirectToAction("Index");
            }

            _logger.LogWarning("Invalid model state for saving creation: {Errors}",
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
                _logger.LogInformation("Created new savings goal: {@SavingsGoal}", newGoal);
                return RedirectToAction("Index");
            }

            _logger.LogWarning("Invalid model state for goal creation: {Errors}",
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
                _logger.LogError("Null object received in Edit method.");
                return BadRequest(new { message = "Invalid data received." });
            }

            _logger.LogInformation("Updating saving with data: {@Saving}", saving);

            if (ModelState.IsValid)
            {
                var existingSaving = _db.Savings.FirstOrDefault(s => s.Id == saving.Id);

                if (existingSaving == null)
                {
                    _logger.LogWarning("Saving with ID {Id} not found.", saving.Id);
                    return NotFound(new { message = "Saving not found." });
                }

                existingSaving.Expense = saving.Expense;
                existingSaving.CostOfExpense = saving.CostOfExpense;

                _db.Savings.Update(existingSaving);

                try
                {
                    _db.SaveChanges();
                    _logger.LogInformation("Updated saving: {@Saving}", existingSaving);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while updating saving.");
                    return StatusCode(500, new { message = "Failed to save changes. Internal error." });
                }
            }

            _logger.LogWarning("Invalid model state for update: {Errors}",
                ModelState.Values.SelectMany(v => v.Errors));
            return BadRequest(new { message = "Validation failed." });
        }

        // GET: /Sparing/Delete/5
        public IActionResult Delete(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                _logger.LogWarning("No saving found for deletion with ID: {Id}", id);
                return NotFound();
            }

            return View("/Views/Sparing/Delete.cshtml", saving);
        }

        // POST: /Sparing/DeleteConfirmed
        [HttpPost]
        public IActionResult DeleteConfirmed([FromBody] int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                _logger.LogWarning("No saving found for deletion with ID: {Id}", id);
                return NotFound(new { message = "Saving not found" });
            }

            _db.Savings.Remove(saving);
            _db.SaveChanges();
            _logger.LogInformation("Deleted saving with ID: {Id}", id);

            return Json(new { success = true });
        }
    }
}
