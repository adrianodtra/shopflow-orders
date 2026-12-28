using Orders.SharedKernel;

namespace Orders.Domain.Orders.Events;

public sealed record OrderCancelled(
    OrderId OrderId,
    CancellationReason Reason,
    DateTimeOffset CancelledAt) : IDomainEvent;
