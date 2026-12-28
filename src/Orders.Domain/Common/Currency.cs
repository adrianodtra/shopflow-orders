using Orders.SharedKernel;

namespace Orders.Domain.Common;

public sealed record Currency : ValueObject
{
    public static readonly Currency Brl = new("BRL");

    // internal so pro teste conseguir criar uma segunda moeda
    internal Currency(string code) => Code = code;

    public string Code { get; }

    public static Result<Currency> FromCode(string? code) =>
        code == Brl.Code ? Brl : MoneyErrors.UnsupportedCurrency;
}
