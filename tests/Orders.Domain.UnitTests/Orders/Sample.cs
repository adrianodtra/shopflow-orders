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
}
