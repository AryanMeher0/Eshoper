using ekart.Models;
// using ekart.Repositories;

namespace ekart.Services
{
    public class CartService : ICartService
    {
        // private readonly ICartRepository _cartRepository;
        // private readonly IProductRepository _productRepository;

        // public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        // {
        //     _cartRepository = cartRepository;
        //     _productRepository = productRepository;
        // }
        private static Dictionary<int, Cart> _carts = new Dictionary<int, Cart>();
        public Cart AddToCart(int userId, int productId, int quantity)
        {
            if (!_carts.ContainsKey(userId))
            {
                _carts[userId] = new Cart
                {
                    UserId = userId,
                    Items = new List<CartItem>(),
                    TotalAmount = 0
                };
            }

            var cart = _carts[userId];

            // 🔴 FAKE product (since no repo)
            var product = new Product
            {
                Id = productId,
                Name = "Sample Product",
                Description = "Temporary product for cart",
                Price = 100,
                Stock = 100,
                SellerId = 0
            };

            var existingItem = cart.Items
                .FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            cart.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);

            return cart;
        }

        public Cart RemoveFromCart(int userId, int productId)
        {
            if (!_carts.ContainsKey(userId))
                throw new Exception("Cart not found");

            var cart = _carts[userId];

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                cart.Items.Remove(item);
            }

            cart.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);

            return cart;
        }
    }
}