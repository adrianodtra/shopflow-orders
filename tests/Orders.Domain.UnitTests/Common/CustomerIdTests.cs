using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class CustomerIdTests
{
    private static readonly Guid Value = Guid.NewGuid();

    [Fact]
    public void Create_WhenFilled_KeepsTheValue() => CustomerId.Create(Value).Value.Value.ShouldBe(Value);

    [Fact]
    public void Create_WhenEmpty_ReturnsError() => CustomerId.Create(Guid.Empty).Error.ShouldBe(CustomerIdErrors.Empty);

    [Fact]
    public void Equals_WhenSameValue_ReturnsTrue() => CustomerId.Create(Value).Value.ShouldBe(CustomerId.Create(Value).Value);

    [Fact]
    public void Equals_WhenValueDiffers_ReturnsFalse() =>
        CustomerId.Create(Value).Value.ShouldNotBe(CustomerId.Create(Guid.NewGuid()).Value);
}
