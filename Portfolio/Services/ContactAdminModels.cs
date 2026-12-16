using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace Portfolio.Services;

public sealed class ContactLinkEdit : IValidatableObject
{
    public int Id { get; set; }
    public string Icon { get; set; } = "link";
    public string Url { get; set; } = "";
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public int? SiteDefaultLanguageId { get; set; }
    public Dictionary<int, string?> Translations { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DisplayOrder < 0)
            yield return new ValidationResult("A ordem de exibição não pode ser negativa.", [nameof(DisplayOrder)]);

        if (!ContactIconCatalog.IsKnown(Icon))
            yield return new ValidationResult("Selecione um ícone válido.", [nameof(Icon)]);

        if (!ContactDestinationValidator.TryNormalize(Url, out _, out var error))
            yield return new ValidationResult(error, [nameof(Url)]);

        if (SiteDefaultLanguageId is int defaultLanguageId
            && (!Translations.TryGetValue(defaultLanguageId, out var defaultName)
                || string.IsNullOrWhiteSpace(defaultName)))
            yield return new ValidationResult(
                "Informe o rótulo no idioma padrão do site.",
                [nameof(Translations)]);

        if (Translations.Values.Any(value => value?.Length > 200))
            yield return new ValidationResult(
                "Cada rótulo deve ter no máximo 200 caracteres.",
                [nameof(Translations)]);
    }
}

public sealed class ContactLinkListItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "link";
    public string Url { get; set; } = "";
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; }
    public Dictionary<int, string?> Translations { get; set; } = [];
}

public sealed class ContactLinkView
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "link";
    public string Url { get; set; } = "";
    public int DisplayOrder { get; set; }
}

public sealed record ContactIconOption(string Key, string Label);

public static class ContactIconCatalog
{
    public static IReadOnlyList<ContactIconOption> Options { get; } =
    [
        new("mail", "E-mail"),
        new("github", "GitHub"),
        new("linkedin", "LinkedIn"),
        new("instagram", "Instagram"),
        new("globe", "Site"),
        new("phone", "Telefone"),
        new("link", "Link genérico")
    ];

    public static bool IsKnown(string? key)
        => Options.Any(option => string.Equals(option.Key, key, StringComparison.OrdinalIgnoreCase));

    public static string NormalizeOrDefault(string? key)
        => Options.FirstOrDefault(option => string.Equals(option.Key, key, StringComparison.OrdinalIgnoreCase))?.Key
            ?? "link";
}

public static class ContactDestinationValidator
{
    private const int MaxLength = 2048;

    public static string Normalize(string? value)
    {
        if (!TryNormalize(value, out var normalized, out var error))
            throw new InvalidOperationException(error);
        return normalized;
    }

    public static bool TryNormalize(string? value, out string normalized, out string error)
    {
        normalized = "";
        error = "Informe um e-mail válido ou uma URL HTTP(S).";

        var input = value?.Trim();
        if (string.IsNullOrWhiteSpace(input) || input.Length > MaxLength || input.Any(char.IsControl))
            return false;

        if (input.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
        {
            var address = input["mailto:".Length..];
            if (!TryNormalizeEmail(address, out var email))
                return false;
            normalized = $"mailto:{email}";
            error = "";
            return true;
        }

        if (!input.Contains("://", StringComparison.Ordinal)
            && TryNormalizeEmail(input, out var plainEmail))
        {
            normalized = $"mailto:{plainEmail}";
            error = "";
            return true;
        }

        if (!Uri.TryCreate(input, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https")
            || string.IsNullOrWhiteSpace(uri.Host)
            || !string.IsNullOrEmpty(uri.UserInfo))
            return false;

        normalized = uri.AbsoluteUri;
        error = "";
        return true;
    }

    public static bool TryGetEmail(string? value, out string email)
    {
        email = "";
        if (value is null || !value.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            return false;

        email = value["mailto:".Length..];
        return TryNormalizeEmail(email, out email);
    }

    private static bool TryNormalizeEmail(string value, out string normalized)
    {
        normalized = "";
        if (string.IsNullOrWhiteSpace(value)
            || value.Contains('?')
            || value.Contains('#')
            || value.Any(char.IsControl))
            return false;

        try
        {
            var parsed = new MailAddress(value.Trim());
            if (!string.Equals(parsed.Address, value.Trim(), StringComparison.OrdinalIgnoreCase))
                return false;
            normalized = parsed.Address;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
