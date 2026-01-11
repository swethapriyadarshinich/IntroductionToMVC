using IntroductionToMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace IntroductionToMVC.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            return View();
        }
    }
}
