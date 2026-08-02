using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayFlow.Domain.Entities;

namespace PayFlow.Infrastructure.DataAccess.Configurations;

public class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        builder.ToTable("Transfers");

        builder.ConfigureBase();

        builder.HasOne(x => x.PayerWallet)
            .WithMany()
            .HasForeignKey(x => x.PayerWalletId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.PayeeWallet)
            .WithMany()
            .HasForeignKey(x => x.PayeeWalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();
    }
}
