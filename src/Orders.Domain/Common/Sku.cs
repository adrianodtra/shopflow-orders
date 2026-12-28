using Orders.SharedKernel;

namespace Orders.Domain.Common;

public sealed record Sku : ValueObject
{
    public const int MinLength = 3;
    public const int MaxLength = 32;

    private Sku(string value) => Value = value;

    public string Value { get; }

    public static Result<Sku> Create(string? value)
    {
        if (value is null || value.Length is < MinLength or > MaxLength || !value.All(IsAllowed))
        {
            return SkuErrors.Invalid;
        }

        // abc-1 e ABC-1 sao o mesmo produto
        return new Sku(value.ToUpperInvariant());
    }

    private static bool IsAllowed(char character) => char.IsAsciiLetterOrDigit(character) || character == '-';
}
