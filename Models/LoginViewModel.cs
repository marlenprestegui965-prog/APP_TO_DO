using System.ComponentModel.DataAnnotations;

namespace APP_TO_DO.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Usuario { get; set; }

        [Required]
        public string Password { get; set; }
    }
}