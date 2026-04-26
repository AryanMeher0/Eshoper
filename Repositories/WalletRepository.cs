using ekart.Models;

namespace ekart.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private static List<Wallet> _wallets = new List<Wallet>();

        public Wallet GetWallet(int userId)
        {
            var wallet = _wallets.FirstOrDefault(w => w.UserId == userId);

            if (wallet == null)
            {
                wallet = new Wallet { UserId = userId, Balance = 0 };
                _wallets.Add(wallet);
            }

            return wallet;
        }

        public void UpdateWallet(Wallet wallet)
        {
            // in-memory → nothing needed
        }
    }
}