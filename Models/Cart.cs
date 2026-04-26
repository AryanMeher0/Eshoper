using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ekart.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        // Foreign key linking this cart to a user
        [ForeignKey("UserProfile")]
        public int UserId { get; set; }

        // Navigation property — EF uses this to load the related UserProfile
        // "?" marks it nullable because EF may not always load it eagerly
        public UserProfile? UserProfile { get; set; }

        // Navigation property — EF uses this to load the cart's items
        // "= new()" ensures it's never null, even before items are added
        public List<CartItem> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }
}
