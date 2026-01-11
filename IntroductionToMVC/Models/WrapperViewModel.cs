namespace IntroductionToMVC.Models
{
    public class WrapperViewModel
    {
        public List<EmployeeViewModel> Employees { get; set; }

        public List<CustomerViewModel> Customer { get; set; }

        public PartialCustomerViewModel PartialCustomer { get; set; }
    }
}
