using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ekart.Models
{
    public class Wallet
    {
        // UserId is both the primary key AND the foreign key to UserProfile.
        // This enforces a strict one-to-one relationship — one user, one wallet.
        // EF Core recognises [Key] here and won't auto-generate a separate Id column.
        [Key]
        [ForeignKey("UserProfile")]
        public int UserId { get; set; }

        public decimal Balance { get; set; }

        // Navigation property back to the owner of this wallet (one-to-one)
        public UserProfile? UserProfile { get; set; }
    }
}
