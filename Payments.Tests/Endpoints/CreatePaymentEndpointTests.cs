using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Payments.API.Endpoints;
using Payments.Tests.Helpers;
using System.Net;
using System.Net.Http.Json;

namespace Payments.Tests.Endpoints;

public class CreatePaymentEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private const string _uri = PaymentCreateRequest.Route;

    public CreatePaymentEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ExecuteAsync_WithValidRequest_ShouldReturnCreated()
    {
        var httpClient = _factory.CreateClient();
        var customerId = Guid.NewGuid();

        var request = new PaymentCreateRequest
        {
            CustomerId = customerId,
            ServiceProvider = "SERVICIOS ELÉCTRICOS S.A.",
            Amount = 120.50m
        };

        var response = await httpClient.PostAsJsonAsync(_uri, request);

        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseContent = await response.Content.ReadFromJsonAsync<PaymentCreateResponse>();
        responseContent.Should().NotBeNull();
        responseContent!.CustomerId.Should().Be(customerId);
        responseContent.ServiceProvider.Should().Be("SERVICIOS ELÉCTRICOS S.A.");
        responseContent.Amount.Should().Be(120.50m);
        responseContent.Status.Should().Be("Pending");
        responseContent.Id.Should().NotBeEmpty();

        using (var context = _factory.GetDbContext())
        {
            var payment = await context.Payments.FirstOrDefaultAsync(p => p.Id == responseContent.Id);
            payment.Should().NotBeNull();
            payment!.CustomerId.Value.Should().Be(customerId);
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithAmountExceeding1500_ShouldReturnBadRequest()
    {
        var httpClient = _factory.CreateClient();

        var request = new PaymentCreateRequest
        {
            CustomerId = Guid.NewGuid(),
            ServiceProvider = "SERVICIOS ELÉCTRICOS S.A.",
            Amount = 2000m
        };

        var response = await httpClient.PostAsJsonAsync(_uri, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyCustomerId_ShouldReturnBadRequest()
    {
        var httpClient = _factory.CreateClient();

        var request = new PaymentCreateRequest
        {
            CustomerId = Guid.Empty,
            ServiceProvider = "SERVICIOS ELÉCTRICOS S.A.",
            Amount = 100m
        };

        var response = await httpClient.PostAsJsonAsync(_uri, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExecuteAsync_WithNegativeAmount_ShouldReturnBadRequest()
    {
        var httpClient = _factory.CreateClient();

        var request = new PaymentCreateRequest
        {
            CustomerId = Guid.NewGuid(),
            ServiceProvider = "SERVICIOS ELÉCTRICOS S.A.",
            Amount = -50m
        };

        var response = await httpClient.PostAsJsonAsync(_uri, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyServiceProvider_ShouldReturnBadRequest()
    {
        var httpClient = _factory.CreateClient();

        var request = new PaymentCreateRequest
        {
            CustomerId = Guid.NewGuid(),
            ServiceProvider = string.Empty,
            Amount = 100m
        };

        var response = await httpClient.PostAsJsonAsync(_uri, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

