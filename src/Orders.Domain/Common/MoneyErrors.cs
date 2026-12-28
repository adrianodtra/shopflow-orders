using Orders.SharedKernel;

namespace Orders.Domain.Common;

public static class MoneyErrors
{
    public static readonly Error Negative =
        Error.Validation("Money.Negative", "O valor não pode ser negativo.");

    public static readonly Error TooLarge =
        Error.Validation("Money.TooLarge", "O valor é grande demais.");

    public static readonly Error UnsupportedCurrency =
        Error.Validation("Money.UnsupportedCurrency", "A moeda não é aceita.");

    public static readonly Error CurrencyMismatch =
        Error.BusinessRule("Money.CurrencyMismatch", "Não dá para somar valores de moedas diferentes.");
}
