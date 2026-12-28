using Orders.SharedKernel;

namespace Orders.Domain.Common;

public readonly record struct CustomerId
{
    private CustomerId(Guid value) => Value = value;

    public Guid Value { get; }

    public static Result<CustomerId> Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            return CustomerIdErrors.Empty;
        }

        return new CustomerId(value);
    }
}
