using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using scrumfin.Data;
using scrumfin.Models;

namespace scrumfin.Controllers;

public class OkonomiController : Controller
{
    
    private readonly ILogger<OkonomiController> _logger;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ScrumfinUser> _um;

    public OkonomiController(ILogger<OkonomiController> logger, ApplicationDbContext db, UserManager<ScrumfinUser> um)
    {
        _logger = logger;
        _db = db;
        _um = um;
    }
    
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var user = await _um.Users
            .Include(u => u.Economies)
            .Include(u => u.Savings)
            .Include(u => u.IncomeTypes)
            .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
        if (user == null)
        {
            return NotFound("User not found.");
        }
        var netIncome = user.NetIncome;
        
        var viewModel = new EconomyViewModel
        {
            User = user,
            Economy = new Economy(),
            IncomeType = new IncomeType()
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> CreateExpense(EconomyViewModel model)
    {
        var user = await _um.Users
            .Include(u => u.Economies)
            .Include(u => u.Savings)
            .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
        if (user == null)
        {
            return NotFound("User not found.");
        }
        
        
        if (ModelState.IsValid)
        {
        
            var newEconomy = new Economy
            {
                FixedExpense = model.Economy.FixedExpense,
                FixedExpenseCost = model.Economy.FixedExpenseCost,
                Date = model.Economy.Date,
                userId = user.Id
            };

        
            _db.Economies.Add(newEconomy);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", model);
        }

        return View("Index", model);
    }
    
    public async Task<IActionResult> CreateIncome(EconomyViewModel model)
    {
        var user = await _um.Users
            .Include(u => u.IncomeTypes)
            .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
        if (user == null)
        {
            return NotFound("User not found.");
        }
        
        
        if (ModelState.IsValid)
        {
        
            var newIncome = new IncomeType
            {
                IncomeName = model.IncomeType.IncomeName,
                Amount = model.IncomeType.Amount,
                Date = model.IncomeType.Date,
                userId = user.Id
            };

        
            _db.IncomeTypes.Add(newIncome);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", model);
        }

        return View("Index", model);
    }

    public async Task<IActionResult> DeleteExpense(int id)
    {
        
        _db.Economies.RemoveRange(_db.Economies.Where(e => e.Id == id));
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> DeleteIncome(int id)
    {
        
        _db.IncomeTypes.RemoveRange(_db.IncomeTypes.Where(e => e.Id == id));
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    

    
    
}