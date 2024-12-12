using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

            return View("/Views/Sparing/Index.cshtml", user);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var saving = _db.Savings
                .Include(s => s.SavingsGoals)
                .FirstOrDefault(s => s.Id == id);

            if (saving == null)
            {
                return NotFound(new { message = "Saving not found" });
            }

            return Json(new
            {
                id = saving.Id,
                navn = saving.Expense,
                belop = saving.CostOfExpense
            });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Saving saving)
        {
            if (saving == null || string.IsNullOrWhiteSpace(saving.Expense) || saving.CostOfExpense <= 0)
            {
                return BadRequest(new { message = "Invalid data received." });
            }

            var user = _um.Users.Include(u => u.Savings)
                .FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
            {
                return Unauthorized();
            }

            saving.userId = user.Id;
            _db.Savings.Add(saving);
            _db.SaveChanges();

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Edit([FromBody] Saving saving)
        {
            if (saving == null)
            {
                return BadRequest(new { message = "Invalid data received." });
            }

            var existingSaving = _db.Savings.FirstOrDefault(s => s.Id == saving.Id);

            if (existingSaving == null)
            {
                return NotFound(new { message = "Saving not found" });
            }

            existingSaving.Expense = saving.Expense;
            existingSaving.CostOfExpense = saving.CostOfExpense;

            _db.Savings.Update(existingSaving);
            _db.SaveChanges();

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteConfirmed([FromBody] int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);

            if (saving == null)
            {
                return NotFound(new { message = "Saving not found" });
            }

            _db.Savings.Remove(saving);
            _db.SaveChanges();

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult CreateGoal([FromBody] SavingsGoal goal)
        {
            if (goal == null || string.IsNullOrWhiteSpace(goal.GoalType) || goal.TargetAmount <= 0 || goal.SavingId <= 0)
            {
                return BadRequest(new { message = "Invalid data received. Please check all fields." });
            }

            var saving = _db.Savings.FirstOrDefault(s => s.Id == goal.SavingId);

            if (saving == null)
            {
                return NotFound(new { message = "Associated saving not found." });
            }

            goal.Saving = saving;

            _db.SavingsGoals.Add(goal);
            _db.SaveChanges();

            return Json(new { success = true });
        }
    }
}
