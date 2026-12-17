namespace Portfolio.Services;

public sealed record SiteSectionDefinition(
    string Key,
    string Route,
    string Title,
    string NavigationLabel,
    int DisplayOrder);

public static class SiteSectionCatalog
{
    public static IReadOnlyList<SiteSectionDefinition> Sections { get; } =
    [
        new("hero", "/", "Home", "Home", 1),
        new("projects", "/projects", "Projects", "Projects", 2),
        new("technologies", "/technologies", "Technologies", "Technologies", 3),
        new("experience", "/experience", "Experience", "Experience", 4),
        new("about", "/about", "About", "About", 5),
        new("contact", "/contact", "Contact", "Contact", 6)
    ];

    public static IReadOnlyCollection<string> Keys { get; } = Sections.Select(x => x.Key).ToArray();

    public static bool ContainsKey(string? key)
        => Sections.Any(x => string.Equals(x.Key, key, StringComparison.Ordinal));
}
