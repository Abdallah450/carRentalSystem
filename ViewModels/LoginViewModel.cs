using System.ComponentModel.DataAnnotations;

namespace CarRentalApp.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        public string UserType { get; set; } = "Client"; // "Client" or "Admin"
    }
}
