using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using scrumfin.Data;
using scrumfin.Models;


namespace scrumfin.Controllers;



public class VisualizerController(ApplicationDbContext db, UserManager<ScrumfinUser> um) : Controller
{
    private readonly ApplicationDbContext _db = db;
    private readonly UserManager<ScrumfinUser> _um = um;
    
    
    // GET
    [Authorize]
    public async Task<ViewResult> Index(int? month, int? year)
    {
        var user = await _um.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
        if (user == null)
        {
            return View("NotFound");
        }

        month ??= DateTime.Now.Month;
        year ??= DateTime.Now.Year;
        
        if (month < 1)
        {
            month = 12;
            year--;
        }
        else if (month > 12)
        {
            month = 1;
            year++;
        }
        
        var ownedExpenses = _db.Economies.Where(x => x.userId == user.Id
                                                     && x.Date.Month == month
                                                     && x.Date.Year == year).ToList();
        ViewBag.Labels = ownedExpenses.Select(x => x.FixedExpense);
        ViewBag.Values = ownedExpenses.Select(x => x.FixedExpenseCost);
        ViewBag.Month = month;
        ViewBag.Year = year;

        
        


        return View();    }
}





/*
// Example data
var labels = new[] { "Red", "Blue", "Yellow" };
var values = new[] { 300, 500, 100 };

ViewBag.Labels = labels;
ViewBag.Values = values;
 */
