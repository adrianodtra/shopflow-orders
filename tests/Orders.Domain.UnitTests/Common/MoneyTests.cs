using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class MoneyTests
{
    private static readonly Currency Usd = new("USD");

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(long.MaxValue)]
    public void Create_WhenNotNegative_KeepsCentsAndCurrency(long cents)
    {
        var money = Money.Create(cents, Currency.Brl).Value;

        money.Cents.ShouldBe(cents);
        money.Currency.ShouldBe(Currency.Brl);
    }

    [Fact]
    public void Create_WhenNegative_ReturnsError() =>
        Money.Create(-1, Currency.Brl).Error.ShouldBe(MoneyErrors.Negative);

    [Fact]
    public void Equals_WhenSameCentsAndCurrency_ReturnsTrue() => Brl(1050).ShouldBe(Brl(1050));

    [Fact]
    public void Equals_WhenCurrencyDiffers_ReturnsFalse() =>
        Brl(1050).ShouldNotBe(Money.Create(1050, Usd).Value);

    [Fact]
    public void Add_WhenSameCurrency_SumsWithoutChangingTheOriginals()
    {
        var price = Brl(1050);
        var shipping = Brl(250);

        price.Add(shipping).Value.ShouldBe(Brl(1300));

        price.ShouldBe(Brl(1050));
        shipping.ShouldBe(Brl(250));
    }

    [Fact]
    public void Add_WhenCurrenciesDiffer_ReturnsError() =>
        Brl(1050).Add(Money.Create(1050, Usd).Value).Error.ShouldBe(MoneyErrors.CurrencyMismatch);

    [Fact]
    public void Add_WhenSumIsExactlyTheLimit_ReturnsTheSum() =>
        Brl(long.MaxValue - 1).Add(Brl(1)).Value.ShouldBe(Brl(long.MaxValue));

    [Fact]
    public void Add_WhenSumOverflows_ReturnsError() =>
        Brl(long.MaxValue).Add(Brl(1)).Error.ShouldBe(MoneyErrors.TooLarge);

    [Fact]
    public void MultiplyBy_WhenResultFits_KeepsTheCurrency() =>
        Brl(1050).MultiplyBy(Quantity.Create(3).Value).Value.ShouldBe(Brl(3150));

    [Fact]
    public void MultiplyBy_WhenResultIsTheLargestPossible_ReturnsIt() =>
        Brl(long.MaxValue / 100).MultiplyBy(Quantity.Create(100).Value).Value.Cents.ShouldBe(long.MaxValue / 100 * 100);

    [Fact]
    public void MultiplyBy_WhenResultOverflows_ReturnsError() =>
        Brl((long.MaxValue / 100) + 1).MultiplyBy(Quantity.Create(100).Value).Error.ShouldBe(MoneyErrors.TooLarge);

    private static Money Brl(long cents) => Money.Create(cents, Currency.Brl).Value;
}
