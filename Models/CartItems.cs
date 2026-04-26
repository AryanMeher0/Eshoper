using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ekart.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        // Foreign key — tells EF which Cart this item belongs to
        [ForeignKey("Cart")]
        public int CartId { get; set; }

        // Navigation property back to the parent Cart (many-to-one)
        // "?" marks it nullable because EF may not always load it eagerly
        public Cart? Cart { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}
