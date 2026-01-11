using Microsoft.AspNetCore.Mvc;

namespace IntroductionToMVC.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            // part of business layer 
            return View();
        }


        public IActionResult Load()
        {
            return View();
        }
    }
}
