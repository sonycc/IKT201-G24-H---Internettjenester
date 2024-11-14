using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using scrumfin.Data;
using scrumfin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;


namespace scrumfin.Controllers;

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
    // GET
    
    [Authorize]
    
    /*
    public async Task<IActionResult> Index()
    {
        var user = await _um.Users
            .Include(u => u.Economies)
            .Include(u => u.Savings)
            .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
        if (user == null)
        {
            return NotFound("User not found.");
        }
        
        var savedIncome = user.SavedIncome;
        
        return View(user);
    }
    */
    
    
      // GET: /Sparing/Index
    
        public async Task<IActionResult> Index()
        {
            // Retrieve both savings agreements and goals to display on the main page
            var savings = _db.Savings.ToList();
            var savingsGoals = _db.SavingsGoals.ToList();

        
            var user = await _um.Users
                .Include(u => u.Economies)
                .Include(u => u.Savings)
                .ThenInclude(s => s.SavingsGoals)
                .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
            
            if (user == null)
            {
                return NotFound("User not found.");
            }
        
            var savedIncome = user.SavedIncome;
        

            return View("/Views/Sparing1/Index.cshtml", user);
        }

        // GET: /Sparing/Details/5
        public IActionResult Details(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                return NotFound();
            }

            return View("/Views/Sparing1/Details.cshtml", saving);
        }

        // GET: /Sparing/Create
        public IActionResult Create()
        {
            return View("/Views/Sparing1/Create.cshtml");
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
                return RedirectToAction("Index");
            }

            return View("/Views/Sparing1/Create.cshtml", saving);
        }

        // GET: /Sparing/CreateGoal
        public IActionResult CreateGoal()
        {
            var savingsList = _db.Savings.ToList();
            var viewModel = new CreateGoalViewModel
            {
                SavingsList = new SelectList(savingsList, "Id", "Name")
            };
            return View("/Views/Sparing1/CreateGoal.cshtml", viewModel);
        }

        // POST: /Sparing/CreateGoal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateGoal(CreateGoalViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Set up the new SavingsGoal object
                var newGoal = new SavingsGoal
                {
                    GoalType = viewModel.Goal.GoalType,
                    TargetAmount = viewModel.Goal.TargetAmount,
                    TargetDate = viewModel.Goal.TargetDate,
                    SavingId = viewModel.Goal.SavingId // Link to the selected saving
                };

                // Add the goal to the database
                _db.SavingsGoals.Add(newGoal);
                _db.SaveChanges();

                // Redirect to the Index page to display the updated list
                return RedirectToAction("Index");
            }

            // Reload the savings list in case of an error
            var savingsList = _db.Savings.ToList();
            viewModel.SavingsList = new SelectList(savingsList, "Id", "Name");
            return View("/Views/Sparing1/CreateGoal.cshtml", viewModel);
        }

        // GET: /Sparing/Edit/5
        public IActionResult Edit(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                return NotFound();
            }

            return View("/Views/Sparing1/Edit.cshtml", saving);
        }

        // POST: /Sparing/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Saving saving)
        {
            if (ModelState.IsValid)
            {
                _db.Savings.Update(saving);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View("/Views/Sparing1/Edit.cshtml", saving);
        }

        // GET: /Sparing/Delete/5
        public IActionResult Delete(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                return NotFound();
            }

            return View("/Views/Sparing1/Delete.cshtml", saving);
        }

        // POST: /Sparing/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
            if (saving == null)
            {
                return NotFound();
            }

            _db.Savings.Remove(saving);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
}

