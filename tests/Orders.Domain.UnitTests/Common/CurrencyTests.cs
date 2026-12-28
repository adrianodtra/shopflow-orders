using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class CurrencyTests
{
    [Fact]
    public void FromCode_WhenBrl_ReturnsBrl() => Currency.FromCode("BRL").Value.ShouldBe(Currency.Brl);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("brl")]
    [InlineData("USD")]
    public void FromCode_WhenNotSupported_ReturnsError(string? code) =>
        Currency.FromCode(code).Error.ShouldBe(MoneyErrors.UnsupportedCurrency);
}
