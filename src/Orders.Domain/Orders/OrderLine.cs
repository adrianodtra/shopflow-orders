using Orders.Domain.Common;
using Orders.SharedKernel;

namespace Orders.Domain.Orders;

public sealed class OrderLine : Entity<OrderLineId>
{
    private OrderLine(OrderLineId id, Sku sku, Quantity quantity, Money unitPrice)
        : base(id)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Sku Sku { get; }

    public Quantity Quantity { get; }

    public Money UnitPrice { get; }

    // o Create ja garantiu que a conta cabe
    public Money Subtotal => UnitPrice.MultiplyBy(Quantity).Value;

    public static Result<OrderLine> Create(Sku sku, Quantity quantity, Money unitPrice)
    {
        ArgumentNullException.ThrowIfNull(sku);
        ArgumentNullException.ThrowIfNull(quantity);
        ArgumentNullException.ThrowIfNull(unitPrice);

        return Create(OrderLineId.New(), sku, quantity, unitPrice);
    }

    internal Result<OrderLine> Merge(OrderLine other)
    {
        if (other.Sku != Sku)
        {
            throw new ArgumentException("Só dá para juntar linhas do mesmo SKU.", nameof(other));
        }

        if (other.UnitPrice != UnitPrice)
        {
            return OrderErrors.ConflictingPrices;
        }

        var quantity = Quantity.Add(other.Quantity);

        return quantity.IsFailure ? quantity.Error : Create(Id, Sku, quantity.Value, UnitPrice);
    }

    private static Result<OrderLine> Create(OrderLineId id, Sku sku, Quantity quantity, Money unitPrice)
    {
        var subtotal = unitPrice.MultiplyBy(quantity);

        return subtotal.IsFailure ? subtotal.Error : new OrderLine(id, sku, quantity, unitPrice);
    }
}
