using Orders.SharedKernel;

namespace Orders.Domain.Common;

public static class QuantityErrors
{
    public static readonly Error OutOfRange =
        Error.Validation("Quantity.OutOfRange", $"A quantidade precisa ser de {Quantity.Min} a {Quantity.Max}.");
}
