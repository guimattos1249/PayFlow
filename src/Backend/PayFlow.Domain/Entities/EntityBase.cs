namespace PayFlow.Domain.Entities;

public class EntityBase
{
    public Guid Id { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}
}
