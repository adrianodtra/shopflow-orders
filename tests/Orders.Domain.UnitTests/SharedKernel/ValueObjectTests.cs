using Orders.SharedKernel;

namespace Orders.Domain.UnitTests.SharedKernel;

public class ValueObjectTests
{
    [Fact]
    public void Equals_WhenSameValues_ReturnsTrue()
    {
        var one = new Weight(10, "kg");
        var other = new Weight(10, "kg");

        one.ShouldBe(other);
        (one == other).ShouldBeTrue();
        one.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Theory]
    [InlineData(11, "kg")]
    [InlineData(10, "g")]
    public void Equals_WhenAnyValueDiffers_ReturnsFalse(int amount, string unit) =>
        new Weight(10, "kg").ShouldNotBe(new Weight(amount, unit));

    [Fact]
    public void Equals_WhenTypesDiffer_ReturnsFalse()
    {
        ValueObject weight = new Weight(10, "kg");
        ValueObject volume = new Volume(10, "kg");

        weight.Equals(volume).ShouldBeFalse();
    }

    private sealed record Weight(int Amount, string Unit) : ValueObject;

    private sealed record Volume(int Amount, string Unit) : ValueObject;
}
