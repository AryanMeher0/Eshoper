using ekart.Models;

namespace ekart.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private static List<Order> _orders = new List<Order>();

        public void AddOrder(Order order)
        {
            _orders.Add(order);
        }

        public List<Order> GetOrders(int userId)
        {
            return _orders.Where(o => o.UserId == userId).ToList();
        }
    }
}