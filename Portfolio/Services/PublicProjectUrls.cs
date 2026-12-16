namespace Portfolio.Services;

public static class PublicProjectUrls
{
    public static string? NormalizeExternalHttpUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)
            || value.Length > 2000
            || !Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || string.IsNullOrWhiteSpace(uri.Host)
            || !string.IsNullOrEmpty(uri.UserInfo))
            return null;

        return uri.AbsoluteUri;
    }

    public static string? NormalizeResourceUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        if (trimmed.StartsWith("/", StringComparison.Ordinal)
            && !trimmed.StartsWith("//", StringComparison.Ordinal)
            && !trimmed.Contains('\\')
            && !trimmed.Any(char.IsControl))
            return trimmed;

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps
            || string.IsNullOrWhiteSpace(uri.Host)
            || !string.IsNullOrEmpty(uri.UserInfo))
            return null;

        return uri.AbsoluteUri;
    }
}
