using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
