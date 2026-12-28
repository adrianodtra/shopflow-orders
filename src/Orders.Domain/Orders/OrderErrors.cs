using Orders.SharedKernel;

namespace Orders.Domain.Orders;

public static class OrderErrors
{
    public static readonly Error NoLines = Error.Validation(
        "Order.NoLines",
        "O pedido precisa ter ao menos um item.");

    public static readonly Error ConflictingPrices = Error.Validation(
        "Order.ConflictingPrices",
        "O mesmo SKU veio com preços diferentes.");

    public static readonly Error AlreadyPaid = Error.Conflict(
        "Order.AlreadyPaid",
        "O pedido já está pago.");

    public static readonly Error AlreadyCancelled = Error.Conflict(
        "Order.AlreadyCancelled",
        "O pedido já foi cancelado.");
}
