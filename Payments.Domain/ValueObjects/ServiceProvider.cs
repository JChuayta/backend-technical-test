using Payments.Domain.Common;

namespace Payments.Domain.ValueObjects;

public sealed class ServiceProvider : ValueObject
{
    public string Name { get; private init; }

    private ServiceProvider(string name)
    {
        Name = name;
    }

    public static ServiceProvider Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Service provider name cannot be null or empty", nameof(name));

        if (name.Length > 200)
            throw new ArgumentException("Service provider name cannot exceed 200 characters", nameof(name));

        return new ServiceProvider(name.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
    }

    public override string ToString() => Name;

    public static implicit operator string(ServiceProvider serviceProvider) => serviceProvider.Name;
}