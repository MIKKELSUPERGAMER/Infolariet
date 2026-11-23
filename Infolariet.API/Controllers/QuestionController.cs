using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    public class QuestionController : ControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
