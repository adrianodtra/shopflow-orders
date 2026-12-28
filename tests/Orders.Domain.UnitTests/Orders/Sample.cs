using Orders.Domain.Common;
using Orders.Domain.Orders;

namespace Orders.Domain.UnitTests.Orders;

internal static class Sample
{
    public static OrderLine Line(string sku, int quantity, long cents) => Line(sku, quantity, Brl(cents));

    public static OrderLine Line(string sku, int quantity, Money unitPrice) =>
        OrderLine.Create(SkuOf(sku), QuantityOf(quantity), unitPrice).Value;

    public static Sku SkuOf(string value) => Sku.Create(value).Value;

    public static Quantity QuantityOf(int value) => Quantity.Create(value).Value;

    public static Money Brl(long cents) => Money.Create(cents, Currency.Brl).Value;

    public static PaymentId NewPayment() => PaymentId.Create(Guid.NewGuid()).Value;

    /// <summary>ja vem sem o OrderPlaced, pro teste ver so o evento que interessa</summary>
    public static Order PlacedOrder()
    {
        var order = Order.Place(
            CustomerId.Create(Guid.NewGuid()).Value,
            Email.Create("ana@example.com").Value,
            [Line("CANECA-01", 2, 1050)],
            new FixedClock(new DateTimeOffset(2026, 12, 27, 15, 30, 0, TimeSpan.Zero))).Value;
        order.ClearDomainEvents();

        return order;
    }
}
