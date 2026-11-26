using Microsoft.AspNetCore.Mvc;
namespace StudentApp.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
}
