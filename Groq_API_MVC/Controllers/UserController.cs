using Microsoft.AspNetCore.Mvc;

namespace Groq_API_MVC.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
