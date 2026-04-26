using System.ComponentModel.DataAnnotations;

namespace ekart.DTOs
{
    // This DTO represents the data the client sends when creating a new product.
    //
    // WHY IS SellerEmail NOT HERE?
    // Previously this DTO had a SellerEmail field, which is insecure —
    // a seller could pass any email and list a product under someone else's account.
    // The seller's email is now extracted from the JWT token in the controller
    // (via ClaimTypes.Email) and passed directly to the service.
    // The client only needs to provide the product details.
    public class CreateProductRequest
    {
        [Required]
        public required string Name { get; set; }

        [Required]
        public required string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Stock { get; set; }
    }
}
