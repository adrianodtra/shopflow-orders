using Orders.SharedKernel;

namespace Orders.Domain.Common;

public static class SkuErrors
{
    public static readonly Error Invalid = Error.Validation(
        "Sku.Invalid",
        $"O SKU precisa ter de {Sku.MinLength} a {Sku.MaxLength} caracteres, só com letras sem acento, números e hífen.");
}
