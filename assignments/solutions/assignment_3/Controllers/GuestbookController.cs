using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using assignment_3.Models;
using assignment_3.Data;

public class GuestbookController : Controller
{
    private readonly ApplicationDbContext _context;

    public GuestbookController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Guestbook/
    public IActionResult Index()
    {
        var entries = _context.GuestbookEntries.ToList();
        return View(entries);
    }

    // GET: /Guestbook/Add
    public IActionResult Add()
    {
        return View();
    }

    // POST: /Guestbook/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(GuestbookEntryModel entry)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entry);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(entry);
    }
}