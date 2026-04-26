// ============================================================
// OrderController.cs - Handles Order operations
// Route: /api/order
//
// Access Rules:
// - ONLY logged-in Customers or Admins can place/view orders
//
// WHY NO userId PARAMETER?
// We used to accept userId as a query parameter, which is
// insecure — anyone could pass a different userId and view
// or place orders on behalf of another user.
// Now we read userId directly from the JWT token, which is
// cryptographically signed and cannot be faked.
//
// Flow for placing an order:
// 1. Customer has items in their cart
// 2. Customer calls POST /api/order with their payment mode
// 3. We extract their userId from the JWT token
// 4. The service picks up the cart items, creates an order,
//    and clears the cart
// 5. If payment mode is WALLET, it checks and deducts balance
// ============================================================

using System.Security.Claims;             // Lets us read claims (userId, role, etc.) from the JWT token
using Microsoft.AspNetCore.Mvc;           // Gives us ControllerBase, IActionResult, Ok(), etc.
using Microsoft.AspNetCore.Authorization; // Gives us the [Authorize] attribute
using ekart.Services;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/order")]
    [Authorize(Roles = "Customer,Admin")]  // Only logged-in Customers or Admins can access
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // -------------------------------------------------------
        // POST /api/order
        // Places a new order from the user's current cart
        // Requires: Customer or Admin token
        //
        // Query param: ?paymentMode=WALLET  (or COD, UPI, etc.)
        // userId comes from the JWT token — NOT from the request
        // -------------------------------------------------------
        [HttpPost]
        public IActionResult PlaceOrder(string paymentMode)
        {
            // Step 1: Extract userId from the JWT token
            var userId = GetUserId();

            // Step 2: Reject the request if the claim is missing
            if (userId is null)
                return Unauthorized("User ID claim is missing from token.");

            // Step 3: Call the service to place the order
            // The service will:
            // 1. Get the user's cart
            // 2. Check if cart is not empty
            // 3. If WALLET payment, check and deduct balance
            // 4. Create the order and clear the cart
            var order = _orderService.PlaceOrder(userId.Value, paymentMode);

            return Ok(order);
        }

        // -------------------------------------------------------
        // GET /api/order
        // Returns all orders for the currently logged-in user
        // Requires: Customer or Admin token
        // -------------------------------------------------------
        [HttpGet]
        public IActionResult GetOrders()
        {
            // Extract userId from the JWT token
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized("User ID claim is missing from token.");

            var orders = _orderService.GetOrders(userId.Value);

            return Ok(orders);
        }

        // --------------------------------------------------------
        // PRIVATE HELPER: GetUserId()
        // Reads the "userId" claim from the JWT token attached
        // to the current HTTP request.
        // Returns null if the claim is missing or not a valid int.
        // --------------------------------------------------------
        private int? GetUserId()
        {
            var claim = HttpContext.User.FindFirstValue("userId");
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
