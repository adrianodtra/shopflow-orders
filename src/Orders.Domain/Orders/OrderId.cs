namespace Orders.Domain.Orders;

public readonly record struct OrderId
{
    private OrderId(Guid value) => Value = value;

    public Guid Value { get; }

    public static OrderId New() => new(Guid.CreateVersion7());
}
