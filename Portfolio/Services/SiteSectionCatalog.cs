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
        new("hero", "/#inicio", "Hero", "Hero", 1),
        new("projects", "/#projetos", "Projects", "Projects", 2),
        new("technologies", "/#tecnologias", "Technologies", "Technologies", 3),
        new("experience", "/#experiencia", "Experience", "Experience", 4),
        new("about", "/#sobre", "About", "About", 5),
        new("contact", "/#contato", "Contact", "Contact", 6)
    ];

    public static IReadOnlyCollection<string> Keys { get; } = Sections.Select(x => x.Key).ToArray();

    public static bool ContainsKey(string? key)
        => Sections.Any(x => string.Equals(x.Key, key, StringComparison.Ordinal));
}
