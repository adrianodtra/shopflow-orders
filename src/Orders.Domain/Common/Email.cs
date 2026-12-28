using Orders.SharedKernel;

namespace Orders.Domain.Common;

/// <summary>checagem simples de proposito, regra rigida demais recusa email que existe</summary>
public sealed record Email : ValueObject
{
    public const int MaxLength = 254;

    private Email(string value) => Value = value;

    public string Value { get; }

    public static Result<Email> Create(string? value)
    {
        if (value is null || value.Length > MaxLength || value.Any(IsForbidden))
        {
            return EmailErrors.Invalid;
        }

        if (value.Split('@') is not [{ Length: > 0 }, var domain] || !IsDomain(domain))
        {
            return EmailErrors.Invalid;
        }

        return new Email(value.ToLowerInvariant());
    }

    private static bool IsForbidden(char character) => char.IsWhiteSpace(character) || char.IsControl(character);

    private static bool IsDomain(string domain)
    {
        var labels = domain.Split('.');

        return labels.Length > 1 && labels.All(label => label.Length > 0);
    }
}
