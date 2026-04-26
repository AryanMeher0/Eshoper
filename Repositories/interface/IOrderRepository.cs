using ekart.Models;

namespace ekart.Repositories
{
    public interface IOrderRepository
    {
        void AddOrder(Order order);
        List<Order> GetOrders(int userId);
    }
}