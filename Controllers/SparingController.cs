using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using scrumfin.Data;
using scrumfin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
}