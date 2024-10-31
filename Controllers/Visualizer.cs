using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Controllers;

public class Visualizer : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}