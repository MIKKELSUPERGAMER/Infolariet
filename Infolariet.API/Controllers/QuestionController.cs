using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class QuestionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
