using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Controllers;

public class VisualizerController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}