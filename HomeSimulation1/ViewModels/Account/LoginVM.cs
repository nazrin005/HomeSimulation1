using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.ViewModels.Account
{
    public class LoginVM
    {

        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
