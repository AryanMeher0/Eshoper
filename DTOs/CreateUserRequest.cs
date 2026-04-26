using System.ComponentModel.DataAnnotations;

namespace ekart.DTOs
{
    public class CreateUserRequest
    {
        [Required]
        public required string UserName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string LoginType { get; set; }  // Customer, Seller

        [Required]
        public required string Password { get; set; }
    }
}