using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ekart.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }
        public required string Description { get; set; }

        public decimal Price { get; set; }
        public int Stock { get; set; }

        // Foreign key — replaces SellerEmail.
        // Storing an int ID is safer and faster than matching on email strings,
        // and it won't break if a seller changes their email.
        [ForeignKey("Seller")]
        public int SellerId { get; set; }

        // Navigation property — lets EF load the full seller object when needed
        public UserProfile? Seller { get; set; }
    }
}
