namespace Orders.SharedKernel;

/// <summary>pra falha esperada, tipo pedido ja pago. bug e queda de infra continuam sendo exception</summary>
public class Result
{
    private readonly Error? _error;

    private protected Result(Error? error) => _error = error;

    public bool IsSuccess => _error is null;

    public bool IsFailure => !IsSuccess;

    public Error Error => _error ?? throw new InvalidOperationException("Resultado de sucesso não tem erro.");

    public static Result Success() => new(null);

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result(error);
    }

    public static Result<TValue> Success<TValue>(TValue value)
        where TValue : notnull
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<TValue>(value);
    }

    public static Result<TValue> Failure<TValue>(Error error)
        where TValue : notnull
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<TValue>(error);
    }

    public static implicit operator Result(Error error) => Failure(error);
}
