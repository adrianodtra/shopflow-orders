namespace Orders.Domain.Orders;

public readonly record struct OrderLineId
{
    private OrderLineId(Guid value) => Value = value;

    public Guid Value { get; }

    public static OrderLineId New() => new(Guid.CreateVersion7());
}
