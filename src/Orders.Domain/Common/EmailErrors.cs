using Orders.SharedKernel;

namespace Orders.Domain.Common;

public static class EmailErrors
{
    public static readonly Error Invalid = Error.Validation("Email.Invalid", "O e-mail não é válido.");
}
