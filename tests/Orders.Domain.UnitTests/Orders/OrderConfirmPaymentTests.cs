using Orders.Domain.Common;
using Orders.Domain.Orders;
using Orders.Domain.Orders.Events;
using static Orders.Domain.UnitTests.Orders.Sample;

namespace Orders.Domain.UnitTests.Orders;

public class OrderConfirmPaymentTests
{
    private static readonly DateTimeOffset PaidAt = new(2026, 12, 27, 16, 0, 0, TimeSpan.Zero);
    private static readonly FixedClock Clock = new(PaidAt);
    private static readonly FixedClock LaterClock = new(PaidAt.AddMinutes(5));

    private readonly Order _order = PlacedOrder();
    private readonly PaymentId _payment = NewPayment();

    [Fact]
    public void ConfirmPayment_WhenAwaitingPayment_MarksAsPaid()
    {
        _order.PaymentId.ShouldBeNull();
        _order.PaidAt.ShouldBeNull();

        _order.ConfirmPayment(_payment, Clock).IsSuccess.ShouldBeTrue();

        _order.Status.ShouldBe(OrderStatus.Paid);
        _order.PaymentId.ShouldBe(_payment);
        _order.PaidAt.ShouldBe(PaidAt);
        _order.DomainEvents.ShouldBe([new OrderPaid(_order.Id, _payment, PaidAt)]);
    }

    [Fact]
    public void ConfirmPayment_WhenRepeatedWithTheSamePayment_SucceedsWithoutChangingAnything()
    {
        _order.ConfirmPayment(_payment, Clock);
        _order.ClearDomainEvents();

        _order.ConfirmPayment(_payment, LaterClock).IsSuccess.ShouldBeTrue();

        _order.PaidAt.ShouldBe(PaidAt);
        _order.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void ConfirmPayment_WhenPaidWithAnotherPayment_ReturnsAlreadyPaidError()
    {
        _order.ConfirmPayment(_payment, Clock);
        _order.ClearDomainEvents();

        _order.ConfirmPayment(NewPayment(), LaterClock).Error.ShouldBe(OrderErrors.AlreadyPaid);

        _order.PaymentId.ShouldBe(_payment);
        _order.PaidAt.ShouldBe(PaidAt);
        _order.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void ConfirmPayment_WhenPaymentIsEmpty_ReturnsErrorAndKeepsWaiting()
    {
        _order.ConfirmPayment(default, Clock).Error.ShouldBe(PaymentIdErrors.Empty);

        _order.Status.ShouldBe(OrderStatus.AwaitingPayment);
        _order.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void ConfirmPayment_WhenCancelled_ReturnsAlreadyCancelledErrorAndStaysCancelled()
    {
        _order.Cancel(CancellationReason.CustomerRequest, Clock);
        _order.ClearDomainEvents();

        _order.ConfirmPayment(_payment, LaterClock).Error.ShouldBe(OrderErrors.AlreadyCancelled);

        _order.Status.ShouldBe(OrderStatus.Cancelled);
        _order.PaymentId.ShouldBeNull();
        _order.PaidAt.ShouldBeNull();
        _order.DomainEvents.ShouldBeEmpty();
    }
}
