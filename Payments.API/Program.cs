using FastEndpoints;
using Payments.API.Extensions;
using Payments.Application;
using Payments.Domain;
using Payments.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFastEndpoints();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Payments API",
        Version = "v1"
    });
    c.CustomSchemaIds(type => type.FullName);
    c.OperationFilter<Payments.API.Swagger.QueryParamOperationFilter>();
});

builder.Services.AddDomainServices();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseFastEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Test"))
{
    await app.ApplyMigrationsAsync();
}

app.Run();