namespace Portfolio.Services;

public sealed record ProjectSectionLabels(
    string AllProjects,
    string Empty,
    string EmptyCategory,
    string CategoryFilters,
    string Carousel,
    string Access,
    string Repository,
    string Previous,
    string Next,
    string Loading,
    string ResultsCountPrefix,
    string LoadError)
{
    public static ProjectSectionLabels EmptyLabels { get; } = new("", "", "", "", "", "", "", "", "", "", "", "");

    public static ProjectSectionLabels From(IReadOnlyDictionary<string, string> values)
        => new(
            SiteInterfaceTextCatalog.Text(values, "projects.allProjects"),
            SiteInterfaceTextCatalog.Text(values, "projects.empty"),
            SiteInterfaceTextCatalog.Text(values, "projects.emptyCategory"),
            SiteInterfaceTextCatalog.Text(values, "projects.categoryFilters"),
            SiteInterfaceTextCatalog.Text(values, "projects.carousel"),
            SiteInterfaceTextCatalog.AccessLabel(values, "projectDetails.access"),
            SiteInterfaceTextCatalog.Text(values, "projects.repository"),
            SiteInterfaceTextCatalog.Text(values, "projects.previous"),
            SiteInterfaceTextCatalog.Text(values, "projects.next"),
            SiteInterfaceTextCatalog.Text(values, "projects.loading"),
            SiteInterfaceTextCatalog.Text(values, "projects.resultsCountPrefix"),
            SiteInterfaceTextCatalog.Text(values, "projects.loadError"));
}
