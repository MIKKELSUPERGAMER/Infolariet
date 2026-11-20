using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class InfoPageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
