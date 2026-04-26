// ============================================================
// ProductController.cs - Handles all Product operations
// Route: /api/products
//
// Access Rules:
// - GET (browse/search):   PUBLIC - no token needed (guests can browse)
// - POST (add product):    Seller or Admin only
// - PUT (edit product):    Seller (own products only) or Admin (any product)
// - DELETE (remove):       Seller (own products only) or Admin (any product)
//
// The role is read from the JWT token that the user sends in the header
// ============================================================

using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using ekart.Services;
using ekart.DTOs;
using System.Security.Claims;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        // ProductService handles all product business logic
        private readonly ProductService _productService;

        // Constructor - ASP.NET injects ProductService automatically
        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        // -------------------------------------------------------
        // GET /api/products
        // Returns all products - PUBLIC, no token needed
        // A guest can browse all products without logging in
        // -------------------------------------------------------
        [HttpGet]
        public IActionResult GetProducts()
        {
            // Get all products from the service
            var products = _productService.GetProducts();

            // Return the list with 200 OK
            return Ok(products);
        }

        // -------------------------------------------------------
        // GET /api/products/{id}
        // Returns a single product by ID - PUBLIC, no token needed
        // A guest can view product details without logging in
        // -------------------------------------------------------
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            // Get the product by ID from the service
            // If not found, the service throws KeyNotFoundException
            // which ExceptionMiddleware catches and returns 404
            var product = _productService.GetById(id);

            // Return the product with 200 OK
            return Ok(product);
        }

        // -------------------------------------------------------
        // POST /api/products
        // Adds a new product - SELLER or ADMIN only
        // The seller's email is automatically taken from their JWT token
        // so they cannot fake being another seller
        // -------------------------------------------------------
        [HttpPost]
        [Authorize(Roles = "Seller,Admin")]  // Only Seller or Admin can reach this
        public IActionResult AddProduct(CreateProductRequest request)
        {
            // Read the logged-in seller's userId from the JWT token
            var sellerId = GetUserId();
            if (sellerId is null)
                return Unauthorized("User ID claim is missing from token.");

            _productService.AddProduct(request, sellerId.Value);

            return Ok(new { message = "Product added successfully" });
        }

        // -------------------------------------------------------
        // PUT /api/products/{id}
        // Updates an existing product - SELLER or ADMIN only
        // Sellers can only update their OWN products
        // Admin can update ANY product
        // -------------------------------------------------------
        [HttpPut("{id}")]
        [Authorize(Roles = "Seller,Admin")]  // Only Seller or Admin can reach this
        public IActionResult UpdateProduct(int id, CreateProductRequest request)
        {
            // Read the logged-in user's id and role from the JWT token
            var callerId = GetUserId();
            if (callerId is null)
                return Unauthorized("User ID claim is missing from token.");

            var callerRole = User.FindFirstValue(ClaimTypes.Role)!;

            _productService.UpdateProduct(id, request, callerId.Value, callerRole);

            return Ok(new { message = "Product updated successfully" });
        }

        // -------------------------------------------------------
        // DELETE /api/products/{id}
        // Deletes a product - SELLER or ADMIN only
        // Sellers can only delete their OWN products
        // Admin can delete ANY product
        // -------------------------------------------------------
        [HttpDelete("{id}")]
        [Authorize(Roles = "Seller,Admin")]  // Only Seller or Admin can reach this
        public IActionResult DeleteProduct(int id)
        {
            // Read the logged-in user's id and role from the JWT token
            var callerId = GetUserId();
            if (callerId is null)
                return Unauthorized("User ID claim is missing from token.");

            var callerRole = User.FindFirstValue(ClaimTypes.Role)!;

            _productService.DeleteProduct(id, callerId.Value, callerRole);

            return Ok(new { message = "Product deleted successfully" });
        }

        // Reads the userId claim from the JWT token.
        // Returns null if the claim is absent or cannot be parsed.
        private int? GetUserId()
        {
            var claim = User.FindFirstValue("userId");
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
