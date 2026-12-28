using Orders.Domain.Common;
using Orders.SharedKernel;

namespace Orders.Domain.Orders.Events;

public sealed record OrderPaid(OrderId OrderId, PaymentId PaymentId, DateTimeOffset PaidAt) : IDomainEvent;
