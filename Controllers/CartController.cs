// ============================================================
// CartController.cs - Handles Cart operations
// Route: /api/cart
//
// Access Rules:
// - ONLY logged-in Customers or Admins can use the cart
// - If a guest tries to access, they get 401 Unauthorized
// - This is the "gate" that forces users to register/login
//   before they can add items to the cart
//
// Flow:
// 1. Guest browses products (no token needed)
// 2. Guest tries to add to cart -> gets 401
// 3. Guest registers and logs in -> gets JWT token
// 4. Guest (now Customer) sends token -> can add to cart
// ============================================================

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ekart.Services;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize(Roles = "Customer,Admin")]   // Entire controller requires login as Customer or Admin
    public class CartController : ControllerBase
    {
        // ICartService handles all cart business logic
        private readonly ICartService _cartService;

        // Constructor - ASP.NET injects ICartService automatically
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // -------------------------------------------------------
        // POST /api/cart/add
        // Adds a product to the user's cart
        // Requires: Customer or Admin token
        // -------------------------------------------------------
        [HttpPost("add")]
        public IActionResult AddToCart(int productId, int quantity)
        {
            var userId = GetUserId();
            if (userId is null)
                return Unauthorized("User ID claim is missing from token.");

            var cart = _cartService.AddToCart(userId.Value, productId, quantity);
            return Ok(cart);
        }

        // -------------------------------------------------------
        // DELETE /api/cart/remove
        // Removes a product from the user's cart
        // Requires: Customer or Admin token
        // -------------------------------------------------------
        [HttpDelete("remove")]
        public IActionResult RemoveFromCart(int productId)
        {
            var userId = GetUserId();
            if (userId is null)
                return Unauthorized("User ID claim is missing from token.");

            var cart = _cartService.RemoveFromCart(userId.Value, productId);
            return Ok(cart);
        }

        // Reads the userId claim from the JWT token.
        // Returns null if the claim is absent or cannot be parsed.
        private int? GetUserId()
        {
            var claim = HttpContext.User.FindFirstValue("userId");
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
