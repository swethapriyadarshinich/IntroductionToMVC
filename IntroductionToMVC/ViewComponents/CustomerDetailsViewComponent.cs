using IntroductionToMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace IntroductionToMVC.ViewComponents
{
    public class CustomerDetailsViewComponent : ViewComponent
    {



        public async Task<IViewComponentResult> InvokeAsync()
        {
            // main method

            var customerDetails = GetCustomerDetails();


            return View(customerDetails);
        }



        private List<PartialCustomerViewModel> GetCustomerDetails()
        {

            // calling database

            return new List<PartialCustomerViewModel>()
            {
                new PartialCustomerViewModel()
                {
                    Address =  "Near Market",
                    City = "Delhi"
                },
                new PartialCustomerViewModel()
                {
                    Address =  "Sector 16",
                    City = "Noida"
                },
                new PartialCustomerViewModel()
                {
                    Address =  "Near Market",
                    City = "Delhi"
                }
            };
        }
    }
}
