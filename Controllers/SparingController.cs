using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Controllers;

public class SparingController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}