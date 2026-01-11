using Microsoft.AspNetCore.Mvc;

namespace IntroductionToMVC.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Route("orderdetails/{orderid:int:range(0,2147483647)}")]
        [Route("orderdetails2/{orderid:int:min(1):max(100):required}")]
        public IActionResult Details(int orderid)
        {
            return View();
        }
    }
}
