using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace Portfolio.Services;

public static class PublicProjectRoutes
{
    private static readonly Regex SlugPattern = new(
        "^[a-z0-9]+(?:-[a-z0-9]+)*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool IsValidSlug(string? slug)
        => !string.IsNullOrWhiteSpace(slug)
            && slug.Length <= 160
            && SlugPattern.IsMatch(slug);

    public static string? DetailsUrl(string? slug, string? languageCode = null)
    {
        if (!IsValidSlug(slug))
            return null;

        var path = $"/projects/{slug}";
        return string.IsNullOrWhiteSpace(languageCode)
            ? path
            : QueryHelpers.AddQueryString(path, "lang", languageCode);
    }

    public static string HomeProjectsUrl(string? languageCode = null)
    {
        var path = string.IsNullOrWhiteSpace(languageCode)
            ? "/"
            : QueryHelpers.AddQueryString("/", "lang", languageCode);
        return $"{path}#projetos";
    }
}
