using System.Diagnostics;
using IntroductionToMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace IntroductionToMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration configuration;

        public HomeController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }


        public IActionResult Index()
        {

            var environmentName = configuration.GetSection("UserInformation:EnvironmentName").Value;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
