using System.Text.RegularExpressions;

namespace DomainDrivenCatalog.Domain.ValueObjects;

/// <summary>
/// Value Object representing a Stock Keeping Unit.
/// Normalizes input (Trim, ToUpper, replace 'O' with '0')
/// and validates format: 6-12 alphanumeric characters (digits + uppercase letters, no 'O').
/// </summary>
public sealed partial record Sku
{
    private static readonly Regex FormatRegex = SkuFormatRegex();

    public string Value { get; }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("SKU cannot be empty.", nameof(value));

        // Normalize: trim, upper-case, replace letter O with digit 0
        var normalized = value.Trim().ToUpperInvariant().Replace('O', '0');

        if (!FormatRegex.IsMatch(normalized))
            throw new ArgumentException(
                $"SKU '{normalized}' does not match required format (6-12 alphanumeric characters).",
                nameof(value));

        Value = normalized;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[A-NP-Z0-9]{6,12}$")]
    private static partial Regex SkuFormatRegex();
}
