using PayFlow.Domain.Enums;

namespace PayFlow.Domain.Entities;

public class User : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public EUserType Type { get; set; }

    public bool CanTransfer()
    {
        return Type == EUserType.Common;
    }

    public Wallet? Wallet { get; set; }
}
