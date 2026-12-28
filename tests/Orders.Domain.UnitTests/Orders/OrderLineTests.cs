using Orders.Domain.Common;
using Orders.Domain.Orders;

namespace Orders.Domain.UnitTests.Orders;

public class OrderLineTests
{
    [Fact]
    public void Create_WhenValid_KeepsTheValuesAndCalculatesTheSubtotal()
    {
        var line = Line("CANECA-01", quantity: 3, cents: 1050);

        line.Sku.ShouldBe(SkuOf("CANECA-01"));
        line.Quantity.ShouldBe(QuantityOf(3));
        line.UnitPrice.ShouldBe(Brl(1050));
        line.Subtotal.ShouldBe(Brl(3150));
    }

    [Fact]
    public void Create_WhenCalledTwice_GivesDifferentIds() =>
        Line("CANECA-01", 1, 1050).Id.ShouldNotBe(Line("CANECA-01", 1, 1050).Id);

    [Fact]
    public void Create_WhenSubtotalIsTooLarge_ReturnsError() =>
        OrderLine.Create(SkuOf("CANECA-01"), QuantityOf(2), Brl(long.MaxValue)).Error.ShouldBe(MoneyErrors.TooLarge);

    [Fact]
    public void Merge_WhenSameSkuAndPrice_SumsTheQuantitiesAndKeepsTheId()
    {
        var line = Line("CANECA-01", 2, 1050);

        var merged = line.Merge(Line("CANECA-01", 3, 1050)).Value;

        merged.Id.ShouldBe(line.Id);
        merged.Quantity.ShouldBe(QuantityOf(5));
        merged.Subtotal.ShouldBe(Brl(5250));
        line.Quantity.ShouldBe(QuantityOf(2));
    }

    [Fact]
    public void Merge_WhenPricesDiffer_ReturnsError() =>
        Line("CANECA-01", 1, 1050).Merge(Line("CANECA-01", 1, 990)).Error.ShouldBe(OrderErrors.ConflictingPrices);

    [Fact]
    public void Merge_WhenTotalQuantityPassesTheMax_ReturnsError() =>
        Line("CANECA-01", 60, 1050).Merge(Line("CANECA-01", 41, 1050)).Error.ShouldBe(QuantityErrors.OutOfRange);

    [Fact]
    public void Merge_WhenSubtotalIsTooLarge_ReturnsError() =>
        Line("CANECA-01", 1, long.MaxValue).Merge(Line("CANECA-01", 1, long.MaxValue)).Error.ShouldBe(MoneyErrors.TooLarge);

    [Fact]
    public void Merge_WhenSkusDiffer_Throws() =>
        Should.Throw<ArgumentException>(() => Line("CANECA-01", 1, 1050).Merge(Line("CAMISETA-01", 1, 1050)));

    private static OrderLine Line(string sku, int quantity, long cents) =>
        OrderLine.Create(SkuOf(sku), QuantityOf(quantity), Brl(cents)).Value;

    private static Sku SkuOf(string value) => Sku.Create(value).Value;

    private static Quantity QuantityOf(int value) => Quantity.Create(value).Value;

    private static Money Brl(long cents) => Money.Create(cents, Currency.Brl).Value;
}
