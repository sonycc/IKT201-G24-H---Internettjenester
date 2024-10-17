using scrumfin.Data;
using scrumfin.Models;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Controllers;

public class SparingController : Controller
{
    private readonly ILogger<SparingController> _logger;
    private readonly ApplicationDbContext _db;
    
    public SparingController(ILogger<SparingController> logger, ApplicationDbContext db)
    {
        _logger = logger;
        _db = db;
    }
    // GET
    public IActionResult Index(Saving saving)
    {
        if (ModelState.IsValid)
        {
            _db.Savings.Add(saving);
            _db.SaveChanges();
        }
        
        var savings = _db.Savings.ToList();
        
        return View(savings);
    }
}