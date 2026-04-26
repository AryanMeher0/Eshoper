using ekart.Models;

namespace ekart.Repositories
{
    public class CartRepository : ICartRepository
    {
        private static List<Cart> _carts = new List<Cart>();

        public Cart GetCart(int userId)
        {
            var cart = _carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _carts.Add(cart);
            }

            return cart;
        }

        public void SaveCart(Cart cart)
        {
            // In-memory → already updated reference
        }
    }
}