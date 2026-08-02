namespace PayFlow.Domain.Entities;

public class Wallet
{
    public Guid Id { get; set; }
    public decimal Balance { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public IList<WalletKey> WalletKeys { get; set; } = [];
}
