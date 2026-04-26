using ekart.Models;

namespace ekart.Repositories
{
    public interface ICartRepository
    {
        Cart GetCart(int userId);
        void SaveCart(Cart cart);
    }
}