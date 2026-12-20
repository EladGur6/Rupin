using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

public class EntryController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}