using System.ComponentModel.DataAnnotations;

namespace Application.Application.DTOs.Auth
{

    public class RegisterRequest
    {
        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",  ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Password must contain uppercase, lowercase, number and special character")]
        public string Password { get; set; }
    }


    public class LoginRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }

    //public class LoginRequest
    //{
    //    public string Email { get; set; }
    //    public string Password { get; set; }
    //}
}
