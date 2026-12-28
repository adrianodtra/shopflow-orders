using Orders.SharedKernel;

namespace Orders.Domain.Common;

public readonly record struct PaymentId
{
    private PaymentId(Guid value) => Value = value;

    public Guid Value { get; }

    public static Result<PaymentId> Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            return PaymentIdErrors.Empty;
        }

        return new PaymentId(value);
    }
}
