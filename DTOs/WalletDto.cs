namespace ekart.DTOs
{
    public class WalletDto
    {
        public required string UserId { get; set; }
        public required decimal Balance { get; set; }
        public required string Currency { get; set; }
    }
}