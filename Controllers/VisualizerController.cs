using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Controllers;



public class VisualizerController : Controller
{
    // GET
    //[Authorize]
    public IActionResult Index()
    {
        // Example data
        var labels = new[] { "Red", "Blue", "Yellow" };
        var values = new[] { 300, 500, 100 };

        ViewBag.Labels = labels;
        ViewBag.Values = values;

        return View();    }
}