using PayFlow.Domain.Enums;

namespace PayFlow.Domain.Entities;

public class WalletKey : EntityBase
{
    public string Key { get; set; } = string.Empty;
    public EWalletKeyType WalletKeyType { get; set; }
    public Guid WalletId { get; set; }
    public Wallet Wallet { get; set; } = null!;
}
