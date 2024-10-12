using Microsoft.AspNetCore.Mvc;

namespace assignment_4.Controllers;

public class BlogController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}