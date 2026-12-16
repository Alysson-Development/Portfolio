namespace Portfolio.Services;

public static class ExternalMediaValidator
{
    public static bool TryNormalizeYouTubeEmbedUrl(string? value, out string embedUrl)
    {
        embedUrl = string.Empty;
        if (!TryNormalizeYouTubeUrl(value, out var normalizedUrl)
            || !Uri.TryCreate(normalizedUrl, UriKind.Absolute, out var uri))
            return false;

        var videoId = Microsoft.AspNetCore.WebUtilities.QueryHelpers
            .ParseQuery(uri.Query)
            .GetValueOrDefault("v")
            .FirstOrDefault();
        if (string.IsNullOrWhiteSpace(videoId))
            return false;

        embedUrl = $"https://www.youtube-nocookie.com/embed/{videoId}";
        return true;
    }

    public static bool TryNormalizeYouTubeUrl(string? value, out string normalizedUrl)
    {
        normalizedUrl = string.Empty;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            return false;

        var host = uri.Host.ToLowerInvariant();
        string? videoId = null;
        if (host is "youtu.be" or "www.youtu.be")
            videoId = uri.AbsolutePath.Trim('/').Split('/').FirstOrDefault();
        else if (host is "youtube.com" or "www.youtube.com" or "m.youtube.com")
        {
            videoId = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(uri.Query).GetValueOrDefault("v").FirstOrDefault();
            if (string.IsNullOrWhiteSpace(videoId) && uri.AbsolutePath.StartsWith("/embed/", StringComparison.OrdinalIgnoreCase))
                videoId = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries).Skip(1).FirstOrDefault();
        }

        if (string.IsNullOrWhiteSpace(videoId) || videoId.Length is < 6 or > 20 || !videoId.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_'))
            return false;
        normalizedUrl = $"https://www.youtube.com/watch?v={videoId}";
        return true;
    }
}
