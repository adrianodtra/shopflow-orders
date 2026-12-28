using Orders.SharedKernel;

namespace Orders.Domain.Common;

public sealed record Quantity : ValueObject
{
    public const int Min = 1;
    public const int Max = 100;

    private Quantity(int value) => Value = value;

    public int Value { get; }

    public static Result<Quantity> Create(int value)
    {
        if (value is < Min or > Max)
        {
            return QuantityErrors.OutOfRange;
        }

        return new Quantity(value);
    }

    public Result<Quantity> Add(Quantity other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return Create(Value + other.Value);
    }
}
