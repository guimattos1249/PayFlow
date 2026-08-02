namespace PayFlow.Domain.Entities;

public class Wallet
{
    public Guid Id { get; set; }
    public decimal Balance { get; set; }
    public IList<WalletKey> WalletKeys { get; set; } = [];
}
