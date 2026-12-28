using Orders.SharedKernel;

namespace Orders.Domain.Common;

public sealed record Money : ValueObject
{
    private Money(long cents, Currency currency)
    {
        Cents = cents;
        Currency = currency;
    }

    public long Cents { get; }

    public Currency Currency { get; }

    public static Result<Money> Create(long cents, Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);

        if (cents < 0)
        {
            return MoneyErrors.Negative;
        }

        return new Money(cents, currency);
    }

    public Result<Money> Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (other.Currency != Currency)
        {
            return MoneyErrors.CurrencyMismatch;
        }

        // long estoura calado e o total viraria negativo
        if (Cents > long.MaxValue - other.Cents)
        {
            return MoneyErrors.TooLarge;
        }

        return new Money(Cents + other.Cents, Currency);
    }

    public Result<Money> MultiplyBy(Quantity quantity)
    {
        ArgumentNullException.ThrowIfNull(quantity);

        if (Cents > long.MaxValue / quantity.Value)
        {
            return MoneyErrors.TooLarge;
        }

        return new Money(Cents * quantity.Value, Currency);
    }
}
