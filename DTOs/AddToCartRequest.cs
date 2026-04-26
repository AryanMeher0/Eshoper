using System.ComponentModel.DataAnnotations;

namespace ekart.DTOs
{
    // This DTO represents the data the client sends when adding a product to the cart.
    //
    // WHY IS UserEmail NOT HERE?
    // Previously this DTO had a UserEmail field, which is insecure —
    // a user could pass any email and act on someone else's cart.
    // The email (and userId) are now extracted from the JWT token
    // in the controller, so the client only needs to say WHAT to add.
    public class AddToCartRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
