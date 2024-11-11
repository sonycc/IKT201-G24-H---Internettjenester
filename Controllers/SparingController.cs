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

    // GET: /Sparing/Index
    public IActionResult Index()
    {
        // Henter alle sparingsavtaler fra databasen
        var savings = _db.Savings.ToList();
        return View("/Views/Sparing1/Index.cshtml", savings); // Spesifiserer hele stien
    }

    // GET: /Sparing/Create
    public IActionResult Create()
    {
        // Returnerer view for å opprette en ny sparing
        return View("/Views/Sparing1/Create.cshtml"); // Spesifiserer hele stien
    }

    // POST: /Sparing/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Saving saving)
    {
        if (ModelState.IsValid)
        {
            // Legger til ny sparing i databasen og lagrer
            _db.Savings.Add(saving);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Hvis modellen ikke er gyldig, returner skjemaet igjen med feilmeldinger
        return View("/Views/Sparing1/Create.cshtml", saving); // Spesifiserer hele stien
    }

    // GET: /Sparing/Details/5
    public IActionResult Details(int id)
    {
        // Henter spesifikk sparing basert på ID
        var saving = _db.Savings.FirstOrDefault(s => s.Id == id);

        if (saving == null)
        {
            return NotFound();
        }

        return View("/Views/Sparing1/Details.cshtml", saving); // Spesifiserer hele stien
    }

    // GET: /Sparing/Delete/5
    public IActionResult Delete(int id)
    {
        var saving = _db.Savings.FirstOrDefault(s => s.Id == id);
        if (saving == null)
        {
            return NotFound();
        }

        return View("/Views/Sparing1/Delete.cshtml", saving); // Spesifiserer hele stien
    }

    [HttpPost, ActionName("Delete")]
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

