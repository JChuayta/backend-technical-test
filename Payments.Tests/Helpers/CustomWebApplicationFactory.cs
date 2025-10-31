using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Payments.Infrastructure.Persistence;

namespace Payments.Tests.Helpers;

public class CustomWebApplicationFactory : WebApplicationFactory<Payments.API.Program>, IDisposable
{
    private readonly string _databaseName = $"TestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<PaymentContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<PaymentContext>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);
            });

            services.AddScoped<Domain.Aggregates.PaymentAggregate.IPaymentRepository, Infrastructure.Persistence.Repositories.PaymentRepository>();
            services.AddScoped<Domain.Common.IUnitOfWork, Infrastructure.Persistence.UnitOfWork.UnitOfWork>();
        });

        builder.UseSetting("ASPNETCORE_ENVIRONMENT", "Test");
    }

    public PaymentContext GetDbContext()
    {
        var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PaymentContext>();
        context.Database.EnsureCreated();
        return context;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                using (var scope = Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<PaymentContext>();
                    context.Database.EnsureDeleted();
                }
            }
            catch
            {
            }
        }
        base.Dispose(disposing);
    }
}

