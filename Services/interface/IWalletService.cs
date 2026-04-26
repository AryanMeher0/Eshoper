using ekart.Models;

namespace ekart.Services
{
    public interface IWalletService
    {
        Wallet AddMoney(int userId, decimal amount);
        Wallet GetWallet(int userId);
    }
}