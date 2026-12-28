using Orders.Domain.Common;
using Orders.Domain.Orders.Events;
using Orders.SharedKernel;

namespace Orders.Domain.Orders;

public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderLine> _lines;

    private Order(
        OrderId id,
        CustomerId customerId,
        Email email,
        List<OrderLine> lines,
        Money total,
        DateTimeOffset placedAt)
        : base(id)
    {
        _lines = lines;
        CustomerId = customerId;
        Email = email;
        Total = total;
        PlacedAt = placedAt;
        Status = OrderStatus.AwaitingPayment;
    }

    public CustomerId CustomerId { get; }

    public Email Email { get; }

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    public Money Total { get; }

    public OrderStatus Status { get; private set; }

    public DateTimeOffset PlacedAt { get; }

    public PaymentId? PaymentId { get; private set; }

    public DateTimeOffset? PaidAt { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public CancellationReason? CancellationReason { get; private set; }

    public static Result<Order> Place(
        CustomerId customerId,
        Email email,
        IReadOnlyCollection<OrderLine> lines,
        TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(clock);

        // id eh struct, da pra criar vazio com default e pular o Create
        if (customerId == default)
        {
            return CustomerIdErrors.Empty;
        }

        if (lines.Count == 0)
        {
            return OrderErrors.NoLines;
        }

        var merged = MergeBySku(lines);
        if (merged.IsFailure)
        {
            return merged.Error;
        }

        var total = SumSubtotals(merged.Value);
        if (total.IsFailure)
        {
            return total.Error;
        }

        var order = new Order(OrderId.New(), customerId, email, merged.Value, total.Value, clock.GetUtcNow());
        order.RaiseDomainEvent(
            new OrderPlaced(order.Id, customerId, email, order.Lines, order.Total, order.PlacedAt));

        return order;
    }

    public Result ConfirmPayment(PaymentId paymentId, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);

        if (paymentId == default)
        {
            return PaymentIdErrors.Empty;
        }

        if (Status == OrderStatus.Cancelled)
        {
            return OrderErrors.AlreadyCancelled;
        }

        // a fila pode entregar a mesma aprovacao duas vezes
        if (Status == OrderStatus.Paid)
        {
            return PaymentId == paymentId ? Result.Success() : OrderErrors.AlreadyPaid;
        }

        var paidAt = clock.GetUtcNow();
        Status = OrderStatus.Paid;
        PaymentId = paymentId;
        PaidAt = paidAt;
        RaiseDomainEvent(new OrderPaid(Id, paymentId, paidAt));

        return Result.Success();
    }

    public Result Cancel(CancellationReason reason, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);

        if (!Enum.IsDefined(reason))
        {
            throw new ArgumentOutOfRangeException(nameof(reason), reason, "Motivo de cancelamento desconhecido.");
        }

        if (Status == OrderStatus.Paid)
        {
            return OrderErrors.AlreadyPaid;
        }

        // cliente e pagamento recusado podem cancelar quase juntos, vale o primeiro
        if (Status == OrderStatus.Cancelled)
        {
            return Result.Success();
        }

        var cancelledAt = clock.GetUtcNow();
        Status = OrderStatus.Cancelled;
        CancellationReason = reason;
        CancelledAt = cancelledAt;
        RaiseDomainEvent(new OrderCancelled(Id, reason, cancelledAt));

        return Result.Success();
    }

    private static Result<List<OrderLine>> MergeBySku(IEnumerable<OrderLine> lines)
    {
        var merged = new List<OrderLine>();

        foreach (var line in lines)
        {
            var index = merged.FindIndex(existing => existing.Sku == line.Sku);
            if (index < 0)
            {
                merged.Add(line);
                continue;
            }

            var result = merged[index].Merge(line);
            if (result.IsFailure)
            {
                return result.Error;
            }

            merged[index] = result.Value;
        }

        return merged;
    }

    private static Result<Money> SumSubtotals(List<OrderLine> lines)
    {
        var total = lines[0].Subtotal;

        foreach (var line in lines.Skip(1))
        {
            var sum = total.Add(line.Subtotal);
            if (sum.IsFailure)
            {
                return sum.Error;
            }

            total = sum.Value;
        }

        return total;
    }
}
