using ekart.Models;
using ekart.Repositories;

namespace ekart.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IWalletRepository _walletRepository;
        
        public OrderService(IOrderRepository orderRepository,ICartRepository cartRepository, IWalletRepository walletRepository)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _walletRepository = walletRepository;
        }

        public Order PlaceOrder(int userId, string paymentMode)
        {
            var cart = _cartRepository.GetCart(userId);

            if (cart.Items.Count == 0)
                throw new Exception("Cart is empty");

            if (paymentMode == "WALLET")
            {
                var wallet = _walletRepository.GetWallet(userId);

                if (wallet.Balance < cart.TotalAmount)
                    throw new Exception("Insufficient wallet balance");

                wallet.Balance -= cart.TotalAmount;
            }
            // Map each CartItem to an OrderItem — this creates an independent snapshot
            // so future cart changes never alter the placed order's item history
            var orderItems = cart.Items.Select(cartItem => new OrderItem
            {
                ProductId   = cartItem.ProductId,
                ProductName = cartItem.ProductName,
                Price       = cartItem.Price,
                Quantity    = cartItem.Quantity
            }).ToList();

            var order = new Order
            {
                UserId      = userId,
                Items       = orderItems,
                TotalAmount = cart.TotalAmount,
                OrderStatus = "PLACED",
                PaymentMode = paymentMode
            };

            _orderRepository.AddOrder(order);

            // 🔥 Clear cart after order
            cart.Items.Clear();
            cart.TotalAmount = 0;

            return order;
        }

        public List<Order> GetOrders(int userId)
        {
            return _orderRepository.GetOrders(userId);
        }
    }
}