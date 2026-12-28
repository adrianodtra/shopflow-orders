using Orders.SharedKernel;

namespace Orders.Domain.UnitTests.SharedKernel;

public class ErrorTests
{
    [Fact]
    public void Factories_WhenCalled_SetTheMatchingType()
    {
        Error.Validation("c", "m").Type.ShouldBe(ErrorType.Validation);
        Error.NotFound("c", "m").Type.ShouldBe(ErrorType.NotFound);
        Error.Conflict("c", "m").Type.ShouldBe(ErrorType.Conflict);
        Error.BusinessRule("c", "m").Type.ShouldBe(ErrorType.BusinessRule);
    }

    [Fact]
    public void Factories_WhenCalled_KeepCodeAndMessage()
    {
        var error = Error.Conflict("Order.AlreadyPaid", "Pedido já pago.");

        error.Code.ShouldBe("Order.AlreadyPaid");
        error.Message.ShouldBe("Pedido já pago.");
    }

    [Fact]
    public void Equals_WhenSameContent_ReturnsTrue() =>
        Error.NotFound("c", "m").ShouldBe(Error.NotFound("c", "m"));
}
