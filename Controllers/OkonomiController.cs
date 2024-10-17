using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Controllers;

public class OkonomiController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}