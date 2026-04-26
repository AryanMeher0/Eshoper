using ekart.Models;

namespace ekart.Services
{
    public interface IOrderService
    {
        Order PlaceOrder(int userId, string paymentMode);
        List<Order> GetOrders(int userId);
    }
}