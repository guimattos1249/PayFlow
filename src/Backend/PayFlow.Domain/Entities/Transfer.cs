using PayFlow.Domain.Enums;
namespace PayFlow.Domain.Entities;

public class Transfer : EntityBase
{
    public Guid PayerWalletId { get; set; }
    public Wallet PayerWallet { get; set; } = null!;

    public Guid PayeeWalletId { get; set; }
    public Wallet PayeeWallet { get; set; } = null!;

    public decimal Amount { get; set; }

    public ETransferStatus Status { get; set; }
}
