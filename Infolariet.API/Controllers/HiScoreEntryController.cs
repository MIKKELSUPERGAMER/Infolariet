using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class HiScoreEntryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
