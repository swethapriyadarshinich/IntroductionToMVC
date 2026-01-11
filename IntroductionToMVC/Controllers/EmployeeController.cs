using IntroductionToMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace IntroductionToMVC.Controllers
{
    public class EmployeeController : Controller
    {


        // Actions Methods
        public IActionResult Index()
        {
            // display list of employees on UI 
            // assume making a DB call


            List<EmployeeViewModel> empList = [
                new EmployeeViewModel(){
                    FirstName = "First",
                    LastName = "User"
                },
                new EmployeeViewModel(){
                    FirstName = "Second",
                    LastName = "User"
                }
                ];

            WrapperViewModel model
                 = new WrapperViewModel()
                 {
                     Employees = empList,
                     PartialCustomer = new PartialCustomerViewModel()
                     {
                         Address = "India",
                         City = "Delhi"
                     }
                 };

            return View(model); // UI 
        }

        public IActionResult Details()
        {
            return View();  // UI 
        }
    }
}
