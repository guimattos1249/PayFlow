namespace PayFlow.Domain.Entities;

public class WalletKey : EntityBase
{
    public string Key { get; set; } = string.Empty;
    public Guid WalletId { get; set; }
}
