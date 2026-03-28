using Microsoft.AspNetCore.Mvc;

namespace ArenaPlay.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult AccessDenied() => View();
}
