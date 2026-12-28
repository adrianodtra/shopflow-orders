using Orders.SharedKernel;

namespace Orders.Domain.Common;

public static class PaymentIdErrors
{
    public static readonly Error Empty = Error.Validation("PaymentId.Empty", "O pagamento precisa ser informado.");
}
