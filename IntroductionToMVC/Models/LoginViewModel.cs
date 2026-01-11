using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace IntroductionToMVC.Models
{
    public class LoginViewModel
    {

        [Required(ErrorMessage ="Username is mandatory.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]  // abc@gmail.com // pqr@d.com
        public string UserName { get; set; }

        [MinLength(5,ErrorMessage ="Password should be of 5 chracters of length")]
        [MaxLength(20,ErrorMessage ="Password should be maximum of 20 chracters of length")]
        public string Password { get; set; }

        [Compare("Password",ErrorMessage ="Password and Confirm Password should be same")]
        public string ConfirmPassword { get; set; }

    }
}
