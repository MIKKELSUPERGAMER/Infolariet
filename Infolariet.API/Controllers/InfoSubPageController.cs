using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class InfoSubPageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
