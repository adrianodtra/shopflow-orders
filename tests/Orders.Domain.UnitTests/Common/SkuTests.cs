using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class SkuTests
{
    [Theory]
    [InlineData("CANECA-AZUL-01")]
    [InlineData("123")]
    public void Create_WhenValid_KeepsTheValue(string value) => Sku.Create(value).Value.Value.ShouldBe(value);

    [Fact]
    public void Create_WhenLowercase_StoresUppercase() => Sku.Create("caneca-01").Value.Value.ShouldBe("CANECA-01");

    [Fact]
    public void Equals_WhenOnlyCaseDiffers_ReturnsTrue() =>
        Sku.Create("caneca-01").Value.ShouldBe(Sku.Create("Caneca-01").Value);

    [Theory]
    [InlineData(3)]
    [InlineData(32)]
    public void Create_WhenLengthIsAtTheLimit_Succeeds(int length) =>
        Sku.Create(new string('A', length)).IsSuccess.ShouldBeTrue();

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(33)]
    public void Create_WhenLengthIsOutOfRange_ReturnsError(int length) =>
        Sku.Create(new string('A', length)).Error.ShouldBe(SkuErrors.Invalid);

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("CANECA 01")]
    [InlineData(" CANECA-01")]
    [InlineData("CAFÉ-01")]
    [InlineData("CANECA_01")]
    [InlineData("CANECA-01\n")]
    public void Create_WhenThereIsAnInvalidCharacter_ReturnsError(string? value) =>
        Sku.Create(value).Error.ShouldBe(SkuErrors.Invalid);
}
