using Microsoft.EntityFrameworkCore;
using Payments.Domain.Aggregates.PaymentAggregate;
using System.Reflection;

namespace Payments.Infrastructure.Persistence;

public sealed class PaymentContext : DbContext
{
    public DbSet<Payment> Payments => Set<Payment>();

    public PaymentContext(DbContextOptions<PaymentContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}