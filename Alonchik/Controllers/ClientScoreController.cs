using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

// דירוג לקוח (צוות 9). הכתובת: /ClientScore
public class ClientScoreController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
