using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Domain.Aggregates.PaymentAggregate;
using Payments.Infrastructure.Persistence.ValueConverters;

namespace Payments.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CustomerId)
            .IsRequired()
            .HasConversion(new CustomerIdConverter());

        builder.Property(p => p.ServiceProvider)
            .IsRequired()
            .HasConversion(new ServiceProviderConverter())
            .HasMaxLength(200);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasConversion(new MoneyConverter());
        
        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        builder.HasIndex(p => p.CustomerId);
        builder.HasIndex(p => p.CreatedAt);
        builder.HasIndex(p => p.Status);
    }
}