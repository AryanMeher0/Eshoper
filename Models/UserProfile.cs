using System.ComponentModel.DataAnnotations;

namespace ekart.Models
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        public required string UserName { get; set; }

        public required string Email { get; set; }

        public required string LoginType { get; set; }  // Customer, Seller, Admin

        // Renamed from Password to PasswordHash to make it explicit that
        // this field never holds a plain text password — only a BCrypt hash.
        // This prevents accidental plain text storage and makes the intent clear.
        public required string PasswordHash { get; set; }

        // Navigation property — one user can have one wallet (one-to-one)
        public Wallet? Wallet { get; set; }

        // Navigation property — one seller can have many products (one-to-many)
        public List<Product> Products { get; set; } = new();
    }
}
