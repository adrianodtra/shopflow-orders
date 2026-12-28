using Orders.Domain.Common;
using Orders.Domain.Orders;
using Orders.Domain.Orders.Events;
using Orders.SharedKernel;
using static Orders.Domain.UnitTests.Orders.Sample;

namespace Orders.Domain.UnitTests.Orders;

public class OrderPlaceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 27, 15, 30, 0, TimeSpan.Zero);
    private static readonly CustomerId Customer = CustomerId.Create(Guid.NewGuid()).Value;
    private static readonly Email CustomerEmail = Email.Create("ana@example.com").Value;

    [Fact]
    public void Place_WhenValid_StartsAwaitingPayment()
    {
        var order = Place(Line("CANECA-01", 2, 1050), Line("CAMISETA-01", 1, 4990)).Value;

        order.Id.ShouldNotBe(default);
        order.CustomerId.ShouldBe(Customer);
        order.Email.ShouldBe(CustomerEmail);
        order.Status.ShouldBe(OrderStatus.AwaitingPayment);
        order.PlacedAt.ShouldBe(Now);
        order.Lines.Select(line => line.Sku).ShouldBe([SkuOf("CANECA-01"), SkuOf("CAMISETA-01")]);
    }

    [Fact]
    public void Place_WhenThereAreManyLines_TotalIsTheSumOfSubtotals() =>
        Place(Line("CANECA-01", 2, 1050), Line("CAMISETA-01", 1, 4990)).Value.Total.ShouldBe(Brl(7090));

    [Fact]
    public void Place_WhenSkuRepeats_MergesTheQuantities()
    {
        var order = Place(Line("CANECA-01", 2, 1050), Line("CAMISETA-01", 1, 4990), Line("caneca-01", 3, 1050)).Value;

        order.Lines.Count.ShouldBe(2);
        order.Lines[0].Quantity.ShouldBe(QuantityOf(5));
        order.Total.ShouldBe(Brl(10240));
    }

    [Fact]
    public void Place_WhenValid_RaisesOrderPlacedOnce()
    {
        var order = Place(Line("CANECA-01", 2, 1050)).Value;

        var placed = order.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<OrderPlaced>();
        placed.OrderId.ShouldBe(order.Id);
        placed.CustomerId.ShouldBe(Customer);
        placed.Email.ShouldBe(CustomerEmail);
        placed.Lines.ShouldBe(order.Lines);
        placed.Total.ShouldBe(Brl(2100));
        placed.PlacedAt.ShouldBe(Now);
    }

    [Fact]
    public void Place_WhenCustomerIsEmpty_ReturnsError() =>
        Order.Place(default, CustomerEmail, [Line("CANECA-01", 1, 1050)], new FixedClock(Now))
            .Error.ShouldBe(CustomerIdErrors.Empty);

    [Fact]
    public void Place_WhenThereAreNoLines_ReturnsError() => Place().Error.ShouldBe(OrderErrors.NoLines);

    [Fact]
    public void Place_WhenSameSkuHasDifferentPrices_ReturnsError() =>
        Place(Line("CANECA-01", 1, 1050), Line("CANECA-01", 1, 990)).Error.ShouldBe(OrderErrors.ConflictingPrices);

    [Fact]
    public void Place_WhenRepeatedSkuPassesTheMaxQuantity_ReturnsError() =>
        Place(Line("CANECA-01", 60, 1050), Line("CANECA-01", 41, 1050)).Error.ShouldBe(QuantityErrors.OutOfRange);

    [Fact]
    public void Place_WhenCurrenciesDiffer_ReturnsError()
    {
        var dollars = Money.Create(1050, new Currency("USD")).Value;

        Place(Line("CANECA-01", 1, 1050), Line("CAMISETA-01", 1, dollars)).Error.ShouldBe(MoneyErrors.CurrencyMismatch);
    }

    [Fact]
    public void Place_WhenTotalIsTooLarge_ReturnsError() =>
        Place(Line("CANECA-01", 1, long.MaxValue), Line("CAMISETA-01", 1, 1)).Error.ShouldBe(MoneyErrors.TooLarge);

    [Fact]
    public void Lines_WhenTheOriginalListChanges_StayTheSame()
    {
        List<OrderLine> lines = [Line("CANECA-01", 1, 1050)];
        var order = Order.Place(Customer, CustomerEmail, lines, new FixedClock(Now)).Value;

        lines.Add(Line("CAMISETA-01", 1, 4990));

        order.Lines.Count.ShouldBe(1);
        Should.Throw<NotSupportedException>(() => ((IList<OrderLine>)order.Lines).Clear());
    }

    private static Result<Order> Place(params OrderLine[] lines) =>
        Order.Place(Customer, CustomerEmail, lines, new FixedClock(Now));

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
