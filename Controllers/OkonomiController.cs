using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using scrumfin.Models;

namespace scrumfin.Controllers;

public class OkonomiController : Controller
{
    
    private readonly ILogger<OkonomiController> _logger;
    private readonly UserManager<ScrumfinUser> _um;

    public OkonomiController(ILogger<OkonomiController> logger, UserManager<ScrumfinUser> um)
    {
        _logger = logger;
        _um = um;
    }
    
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

        // Access NetIncome directly, as it is a calculated property
        var netIncome = user.NetIncome;

        // Pass the user model to the view
        return View(user);
    }
    
    
}