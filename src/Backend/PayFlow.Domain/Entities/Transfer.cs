using PayFlow.Domain.Enums;
namespace PayFlow.Domain.Entities;

public class Transfer : EntityBase
{
    public required string PayerWalletKey { get; set; }
    public required string PayeeWalletKey { get; set; }
    public decimal Amount { get; set; }
    public ETransferStatus Status { get; set; }
}
