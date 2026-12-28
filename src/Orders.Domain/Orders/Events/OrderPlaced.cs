using Orders.Domain.Common;
using Orders.SharedKernel;

namespace Orders.Domain.Orders.Events;

public sealed record OrderPlaced(
    OrderId OrderId,
    CustomerId CustomerId,
    Email Email,
    IReadOnlyList<OrderLine> Lines,
    Money Total,
    DateTimeOffset PlacedAt) : IDomainEvent;
