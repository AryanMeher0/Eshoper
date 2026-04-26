using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ekart.Models
{
    // OrderItem is a snapshot of a CartItem at the moment an order is placed.
    // It is intentionally separate from CartItem so that:
    // - Editing or clearing the cart never affects a placed order's history
    // - Each model has its own lifecycle and foreign key relationship
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        // Foreign key — tells EF which Order this item belongs to
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        // Navigation property back to the parent Order (many-to-one)
        public Order? Order { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}
