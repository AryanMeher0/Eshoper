using ekart.Models;

namespace ekart.Repositories
{
    public interface IWalletRepository
    {
        Wallet GetWallet(int userId);
        void UpdateWallet(Wallet wallet);
    }
}