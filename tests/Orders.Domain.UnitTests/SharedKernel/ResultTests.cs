using Orders.SharedKernel;

namespace Orders.Domain.UnitTests.SharedKernel;

public class ResultTests
{
    private static readonly Error AlreadyPaid = Error.Conflict("Order.AlreadyPaid", "Pedido já pago.");

    [Fact]
    public void Success_WhenCreated_IsNotFailure()
    {
        var result = Result.Success();

        result.IsSuccess.ShouldBeTrue();
        result.IsFailure.ShouldBeFalse();
    }

    [Fact]
    public void Failure_WhenCreated_CarriesTheError()
    {
        var result = Result.Failure(AlreadyPaid);

        result.IsSuccess.ShouldBeFalse();
        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(AlreadyPaid);
    }

    [Fact]
    public void Error_WhenSuccess_Throws() =>
        Should.Throw<InvalidOperationException>(() => Result.Success().Error);

    [Fact]
    public void Failure_WhenErrorIsNull_Throws()
    {
        Should.Throw<ArgumentNullException>(() => Result.Failure(null!));
        Should.Throw<ArgumentNullException>(() => Result.Failure<int>(null!));
    }

    [Fact]
    public void Value_WhenSuccess_ReturnsTheValue()
    {
        var result = Result.Success(42);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(42);
    }

    [Fact]
    public void Value_WhenFailure_ThrowsWithTheErrorCode()
    {
        var result = Result.Failure<int>(AlreadyPaid);

        Should.Throw<InvalidOperationException>(() => result.Value).Message.ShouldContain("Order.AlreadyPaid");
    }

    [Fact]
    public void Success_WhenValueIsNull_Throws() =>
        Should.Throw<ArgumentNullException>(() => Result.Success<string>(null!));

    [Fact]
    public void ImplicitConversion_WhenValue_CreatesSuccess()
    {
        Result<int> result = 42;

        result.Value.ShouldBe(42);
    }

    [Fact]
    public void ImplicitConversion_WhenError_CreatesFailure()
    {
        Result result = AlreadyPaid;
        Result<int> resultWithValue = AlreadyPaid;

        result.Error.ShouldBe(AlreadyPaid);
        resultWithValue.Error.ShouldBe(AlreadyPaid);
    }
}
