using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class QuizController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
