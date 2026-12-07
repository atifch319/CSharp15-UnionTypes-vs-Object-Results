namespace OrderManagement.Api.Customers;

public interface ICustomerDirectory
{
    bool Exists(Guid customerId);
}

public sealed class InMemoryCustomerDirectory : ICustomerDirectory
{
    private readonly HashSet<Guid> _customerIds;

    public InMemoryCustomerDirectory(IEnumerable<Guid> customerIds)
    {
        _customerIds = customerIds.ToHashSet();
    }

    public bool Exists(Guid customerId) => _customerIds.Contains(customerId);
}

public static class KnownCustomers
{
    public static readonly Guid NorthwindId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static InMemoryCustomerDirectory CreateDirectory() => new([NorthwindId]);
}
