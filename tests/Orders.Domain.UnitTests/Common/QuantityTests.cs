using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class QuantityTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Create_WhenInRange_KeepsTheValue(int value) => Quantity.Create(value).Value.Value.ShouldBe(value);

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void Create_WhenOutOfRange_ReturnsError(int value) =>
        Quantity.Create(value).Error.ShouldBe(QuantityErrors.OutOfRange);

    [Fact]
    public void Equals_WhenSameValue_ReturnsTrue() => Of(3).ShouldBe(Of(3));

    [Fact]
    public void Add_WhenSumFits_ReturnsTheSum() => Of(60).Add(Of(40)).Value.ShouldBe(Of(100));

    [Fact]
    public void Add_WhenSumPassesTheMax_ReturnsError() =>
        Of(60).Add(Of(41)).Error.ShouldBe(QuantityErrors.OutOfRange);

    private static Quantity Of(int value) => Quantity.Create(value).Value;
}
