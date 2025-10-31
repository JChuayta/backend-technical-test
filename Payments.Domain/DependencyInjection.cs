using Microsoft.Extensions.DependencyInjection;

namespace Payments.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        return services;
    }
}