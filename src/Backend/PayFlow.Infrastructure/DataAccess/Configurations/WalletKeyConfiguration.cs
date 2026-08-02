using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayFlow.Domain.Entities;

namespace PayFlow.Infrastructure.DataAccess.Configurations;

public class WalletKeyConfiguration : IEntityTypeConfiguration<WalletKey>
{
    public void Configure(EntityTypeBuilder<WalletKey> builder)
    {
        builder.ToTable("WalletKeys");

        builder.ConfigureBase();

        builder.Property(x => x.Key)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.WalletKeyType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.WalletId)
            .IsRequired();
    }
}
