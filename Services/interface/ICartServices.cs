using ekart.Models;

namespace ekart.Services
{
    public interface ICartService
    {
        Cart AddToCart(int userId, int productId, int quantity);
        Cart RemoveFromCart(int userId, int productId);
    }
}