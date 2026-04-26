using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ekart.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        // Foreign key linking this order to a user
        [ForeignKey("UserProfile")]
        public int UserId { get; set; }

        // Navigation property — EF uses this to load the related UserProfile
        // "?" marks it nullable because EF may not always load it eagerly
        public UserProfile? UserProfile { get; set; }

        // Navigation property — one Order has many OrderItems (one-to-many)
        // OrderItem is a separate model so cart changes never affect order history
        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }

        public required string OrderStatus { get; set; }

        public required string PaymentMode { get; set; }
    }
}
