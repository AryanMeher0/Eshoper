// ============================================================
// ProductService.cs - Business Logic for Product operations
//
// Responsibilities:
// - Get all products (public)
// - Get a single product by ID (public)
// - Add a product (Seller/Admin only - enforced here)
// - Update a product (Seller can only update their own, Admin can update any)
// - Delete a product (Seller can only delete their own, Admin can delete any)
// ============================================================

using ekart.Models;
using ekart.DTOs;
using ekart.Repositories;

namespace ekart.Services
{
    public class ProductService
    {
        // The repository handles all database/storage operations for products
        private readonly IProductRepository _productRepository;

        // Constructor - ASP.NET injects IProductRepository automatically
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // -------------------------------------------------------
        // GetProducts - Returns all products
        // Called by: ProductController.GetProducts()
        // PUBLIC - no role check needed
        // -------------------------------------------------------
        public List<Product> GetProducts()
        {
            // Fetch all products from the repository and return them
            return _productRepository.GetProducts();
        }

        // -------------------------------------------------------
        // GetById - Returns a single product by its ID
        // Called by: ProductController.GetProduct()
        // PUBLIC - no role check needed
        // -------------------------------------------------------
        public Product GetById(int id)
        {
            // Try to find the product in the repository
            var product = _productRepository.GetById(id);

            // If no product was found, throw a not found error
            // ExceptionMiddleware will catch this and return 404
            if (product == null)
            {
                throw new KeyNotFoundException("Product with ID " + id + " was not found");
            }

            return product;
        }

        // -------------------------------------------------------
        // AddProduct - Adds a new product
        // Called by: ProductController.AddProduct()
        // Only Seller or Admin can call this (enforced in the controller)
        // The seller's email is passed from the JWT token
        // -------------------------------------------------------
        public void AddProduct(CreateProductRequest request, int sellerId)
        {
            // Build the Product object from the request data
            var newProduct = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                SellerId = sellerId   // Automatically set from the logged-in user's token
            };

            // Save the product via the repository
            _productRepository.AddProduct(newProduct);
        }

        // -------------------------------------------------------
        // UpdateProduct - Updates an existing product
        // Called by: ProductController.UpdateProduct()
        // Sellers can only update their OWN products
        // Admins can update ANY product
        // -------------------------------------------------------
        public void UpdateProduct(int id, CreateProductRequest request, int callerId, string callerRole)
        {
            // Step 1: Find the existing product
            var existingProduct = _productRepository.GetById(id);

            if (existingProduct == null)
            {
                throw new KeyNotFoundException("Product with ID " + id + " was not found");
            }

            // Step 2: Check ownership
            // If the caller is NOT an Admin AND their ID does not match the product's SellerId
            // then they are trying to edit someone else's product - deny it
            bool isAdmin = callerRole == "Admin";
            bool isOwner = existingProduct.SellerId == callerId;

            if (isAdmin == false && isOwner == false)
            {
                // ExceptionMiddleware catches this and returns 401
                throw new UnauthorizedAccessException("You can only edit your own products");
            }

            // Step 3: Update the product fields
            existingProduct.Name = request.Name;
            existingProduct.Description = request.Description;
            existingProduct.Price = request.Price;
            existingProduct.Stock = request.Stock;

            // Step 4: Save the updated product via the repository
            _productRepository.UpdateProduct(existingProduct);
        }

        // -------------------------------------------------------
        // DeleteProduct - Deletes a product
        // Called by: ProductController.DeleteProduct()
        // Sellers can only delete their OWN products
        // Admins can delete ANY product
        // -------------------------------------------------------
        public void DeleteProduct(int id, int callerId, string callerRole)
        {
            // Step 1: Find the existing product
            var existingProduct = _productRepository.GetById(id);

            if (existingProduct == null)
            {
                throw new KeyNotFoundException("Product with ID " + id + " was not found");
            }

            // Step 2: Check ownership
            bool isAdmin = callerRole == "Admin";
            bool isOwner = existingProduct.SellerId == callerId;

            if (isAdmin == false && isOwner == false)
            {
                // ExceptionMiddleware catches this and returns 401
                throw new UnauthorizedAccessException("You can only delete your own products");
            }

            // Step 3: Delete the product via the repository
            _productRepository.DeleteProduct(id);
        }
    }
}
