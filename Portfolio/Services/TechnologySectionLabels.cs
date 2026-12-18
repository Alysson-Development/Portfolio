namespace Portfolio.Services;

public sealed record TechnologySectionLabels(
    string Loading,
    string LoadError,
    string EmptyState,
    string OpenDetails,
    string Close)
{
    public static TechnologySectionLabels EmptyLabels { get; } = new("", "", "", "", "");

    public static TechnologySectionLabels From(IReadOnlyDictionary<string, string> values)
        => new(
            SiteInterfaceTextCatalog.Text(values, "technologies.loading"),
            SiteInterfaceTextCatalog.Text(values, "technologies.loadError"),
            SiteInterfaceTextCatalog.Text(values, "technologies.emptyState"),
            SiteInterfaceTextCatalog.Text(values, "technologies.openDetails"),
            SiteInterfaceTextCatalog.Text(values, "technologies.close"));
}
