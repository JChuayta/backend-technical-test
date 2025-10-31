using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Payments.Domain.ValueObjects;

namespace Payments.Infrastructure.Persistence.ValueConverters;

public sealed class ServiceProviderConverter : ValueConverter<ServiceProvider, string>
{
    public ServiceProviderConverter()
        : base(
            v => v.Name,
            v => ServiceProvider.Create(v))
    {
    }
}