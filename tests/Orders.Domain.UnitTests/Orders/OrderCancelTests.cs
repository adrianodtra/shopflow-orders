using Orders.Domain.Orders;
using Orders.Domain.Orders.Events;
using static Orders.Domain.UnitTests.Orders.Sample;

namespace Orders.Domain.UnitTests.Orders;

public class OrderCancelTests
{
    private static readonly DateTimeOffset CancelledAt = new(2026, 12, 27, 16, 0, 0, TimeSpan.Zero);
    private static readonly FixedClock Clock = new(CancelledAt);
    private static readonly FixedClock LaterClock = new(CancelledAt.AddMinutes(5));

    private readonly Order _order = PlacedOrder();

    [Theory]
    [InlineData(CancellationReason.CustomerRequest)]
    [InlineData(CancellationReason.PaymentFailed)]
    public void Cancel_WhenAwaitingPayment_MarksAsCancelledWithTheReason(CancellationReason reason)
    {
        _order.CancelledAt.ShouldBeNull();
        _order.CancellationReason.ShouldBeNull();

        _order.Cancel(reason, Clock).IsSuccess.ShouldBeTrue();

        _order.Status.ShouldBe(OrderStatus.Cancelled);
        _order.CancellationReason.ShouldBe(reason);
        _order.CancelledAt.ShouldBe(CancelledAt);
        _order.DomainEvents.ShouldBe([new OrderCancelled(_order.Id, reason, CancelledAt)]);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_SucceedsAndKeepsTheFirstReason()
    {
        _order.Cancel(CancellationReason.CustomerRequest, Clock);
        _order.ClearDomainEvents();

        _order.Cancel(CancellationReason.PaymentFailed, LaterClock).IsSuccess.ShouldBeTrue();

        _order.CancellationReason.ShouldBe(CancellationReason.CustomerRequest);
        _order.CancelledAt.ShouldBe(CancelledAt);
        _order.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Cancel_WhenOrderIsPaid_ReturnsAlreadyPaidError()
    {
        _order.ConfirmPayment(NewPayment(), Clock);
        _order.ClearDomainEvents();

        _order.Cancel(CancellationReason.CustomerRequest, LaterClock).Error.ShouldBe(OrderErrors.AlreadyPaid);

        _order.Status.ShouldBe(OrderStatus.Paid);
        _order.CancelledAt.ShouldBeNull();
        _order.CancellationReason.ShouldBeNull();
        _order.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Cancel_WhenReasonIsUnknown_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => _order.Cancel((CancellationReason)99, Clock));
}
