using FluentAssertions;
using Payments.API.Endpoints;
using Payments.Application.Payments.Queries.GetPaymentsByCustomerId;
using Payments.Domain.Aggregates.PaymentAggregate;
using Payments.Domain.ValueObjects;
using Payments.Tests.Helpers;
using System.Net;
using System.Net.Http.Json;
using ServiceProvider = Payments.Domain.ValueObjects.ServiceProvider;

namespace Payments.Tests.Endpoints;

public class GetPaymentsByCustomerIdEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private const string _uri = GetPaymentsByCustomerIdRequest.Route;

    public GetPaymentsByCustomerIdEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ExecuteAsync_WithExistingCustomerId_ShouldReturnPayments()
    {
        var httpClient = _factory.CreateClient();
        var customerId = Guid.NewGuid();
        
        var payment1 = Payment.Create(
            CustomerId.Create(customerId),
            ServiceProvider.Create("SERVICIOS ELÉCTRICOS S.A."),
            Money.Create(120.50m)
        );
        
        var payment2 = Payment.Create(
            CustomerId.Create(customerId),
            ServiceProvider.Create("SERVICIOS DE AGUA"),
            Money.Create(85.00m)
        );
        
        using (var context = _factory.GetDbContext())
        {
            context.Payments.Add(payment1);
            context.Payments.Add(payment2);
            await context.SaveChangesAsync();
        }

        var response = await httpClient.GetAsync($"{_uri}?customerId={customerId}");

        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<List<GetPaymentsByCustomerIdResult>>();
        result.Should().NotBeNull();
        result!.Should().HaveCount(2);
        result.Should().OnlyContain(p => p.PaymentId == payment1.Id || p.PaymentId == payment2.Id);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonExistentCustomerId_ShouldReturnEmptyList()
    {
        var httpClient = _factory.CreateClient();
        var existingCustomerId = Guid.NewGuid();
        var nonExistentCustomerId = Guid.NewGuid();
        
        var payment = Payment.Create(
            CustomerId.Create(existingCustomerId),
            ServiceProvider.Create("SERVICIOS ELÉCTRICOS S.A."),
            Money.Create(120.50m)
        );
        
        using (var context = _factory.GetDbContext())
        {
            context.Payments.Add(payment);
            await context.SaveChangesAsync();
        }

        var response = await httpClient.GetAsync($"{_uri}?customerId={nonExistentCustomerId}");

        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<List<GetPaymentsByCustomerIdResult>>();
        result.Should().NotBeNull();
        result!.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnPaymentsOrderedByCreatedAtDescending()
    {
        var httpClient = _factory.CreateClient();
        var customerId = Guid.NewGuid();
        
        var payment1 = Payment.Create(
            CustomerId.Create(customerId),
            ServiceProvider.Create("SERVICIOS ELÉCTRICOS S.A."),
            Money.Create(120.50m)
        );
        
        await Task.Delay(10);
        
        var payment2 = Payment.Create(
            CustomerId.Create(customerId),
            ServiceProvider.Create("SERVICIOS DE AGUA"),
            Money.Create(85.00m)
        );
        
        using (var context = _factory.GetDbContext())
        {
            context.Payments.Add(payment1);
            context.Payments.Add(payment2);
            await context.SaveChangesAsync();
        }

        var response = await httpClient.GetAsync($"{_uri}?customerId={customerId}");

        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<List<GetPaymentsByCustomerIdResult>>();
        result.Should().NotBeNull();
        result!.Should().HaveCount(2);
        result[0].CreatedAt.Should().BeAfter(result[1].CreatedAt);
    }

    [Fact]
    public async Task ExecuteAsync_WithDifferentCustomerIds_ShouldReturnOnlyMatchingPayments()
    {
        var httpClient = _factory.CreateClient();
        var customerId1 = Guid.NewGuid();
        var customerId2 = Guid.NewGuid();
        
        var payment1 = Payment.Create(
            CustomerId.Create(customerId1),
            ServiceProvider.Create("SERVICIOS ELÉCTRICOS S.A."),
            Money.Create(120.50m)
        );
        
        var payment2 = Payment.Create(
            CustomerId.Create(customerId2),
            ServiceProvider.Create("SERVICIOS DE AGUA"),
            Money.Create(85.00m)
        );
        
        using (var context = _factory.GetDbContext())
        {
            context.Payments.Add(payment1);
            context.Payments.Add(payment2);
            await context.SaveChangesAsync();
        }

        var response = await httpClient.GetAsync($"{_uri}?customerId={customerId1}");

        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<List<GetPaymentsByCustomerIdResult>>();
        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result[0].PaymentId.Should().Be(payment1.Id);
    }
}

