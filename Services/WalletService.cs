using ekart.Models;
using ekart.Repositories;

namespace ekart.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;

        public WalletService(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public Wallet AddMoney(int userId, decimal amount)
        {
            var wallet = _walletRepository.GetWallet(userId);
            wallet.Balance += amount;
            return wallet;
        }

        public Wallet GetWallet(int userId)
        {
            return _walletRepository.GetWallet(userId);
        }
    }
}