using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class PaymentIdTests
{
    private static readonly Guid Value = Guid.NewGuid();

    [Fact]
    public void Create_WhenFilled_KeepsTheValue() => PaymentId.Create(Value).Value.Value.ShouldBe(Value);

    [Fact]
    public void Create_WhenEmpty_ReturnsError() => PaymentId.Create(Guid.Empty).Error.ShouldBe(PaymentIdErrors.Empty);

    [Fact]
    public void Equals_WhenSameValue_ReturnsTrue() => PaymentId.Create(Value).Value.ShouldBe(PaymentId.Create(Value).Value);

    [Fact]
    public void Equals_WhenValueDiffers_ReturnsFalse() =>
        PaymentId.Create(Value).Value.ShouldNotBe(PaymentId.Create(Guid.NewGuid()).Value);
}
