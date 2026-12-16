using Microsoft.AspNetCore.WebUtilities;

namespace Portfolio.Services;

public static class PublicNavigationRoutes
{
    public static string WithLanguage(string route, string? languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode))
            return route;

        var fragmentIndex = route.IndexOf('#');
        if (fragmentIndex < 0)
            return QueryHelpers.AddQueryString(route, "lang", languageCode);

        var path = route[..fragmentIndex];
        var fragment = route[fragmentIndex..];
        return $"{QueryHelpers.AddQueryString(path, "lang", languageCode)}{fragment}";
    }
}
