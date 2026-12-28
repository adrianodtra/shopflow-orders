using Orders.SharedKernel;

namespace Orders.Domain.Common;

public static class CustomerIdErrors
{
    public static readonly Error Empty = Error.Validation("CustomerId.Empty", "O cliente precisa ser informado.");
}
