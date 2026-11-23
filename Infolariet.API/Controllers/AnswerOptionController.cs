using Microsoft.AspNetCore.Mvc;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnswerOptionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
