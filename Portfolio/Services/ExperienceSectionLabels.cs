using Portfolio.Models;

namespace Portfolio.Services;

public sealed record ExperienceSectionLabels(
    string Loading,
    string LoadError,
    string EmptyState,
    string CategoryFilters,
    string AllCategories,
    string ViewDetails,
    string Close,
    string Period,
    string Current,
    string Details,
    string Gallery,
    string PreviousImage,
    string NextImage,
    string ViewFullscreenImage,
    string CloseFullscreenImage,
    string ZoomIn,
    string ZoomOut,
    string Of,
    string ViewPublication,
    string RelatedProjects,
    string ViewProjectDetails)
{
    public static ExperienceSectionLabels EmptyLabels { get; } =
        new("", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");

    public static ExperienceSectionLabels From(IReadOnlyDictionary<string, string> values)
        => new(
            SiteInterfaceTextCatalog.Text(values, "experience.loading"),
            SiteInterfaceTextCatalog.Text(values, "experience.loadError"),
            SiteInterfaceTextCatalog.Text(values, "experience.emptyState"),
            SiteInterfaceTextCatalog.Text(values, "experience.categoryFilters"),
            SiteInterfaceTextCatalog.Text(values, "experience.allCategories"),
            SiteInterfaceTextCatalog.Text(values, "experience.viewDetails"),
            SiteInterfaceTextCatalog.Text(values, "experience.close"),
            SiteInterfaceTextCatalog.Text(values, "experience.period"),
            SiteInterfaceTextCatalog.Text(values, "experience.current"),
            SiteInterfaceTextCatalog.Text(values, "experience.details"),
            SiteInterfaceTextCatalog.Text(values, "experience.gallery"),
            SiteInterfaceTextCatalog.Text(values, "experience.previousImage"),
            SiteInterfaceTextCatalog.Text(values, "experience.nextImage"),
            SiteInterfaceTextCatalog.Text(values, "experience.viewFullscreenImage"),
            SiteInterfaceTextCatalog.Text(values, "experience.closeFullscreenImage"),
            SiteInterfaceTextCatalog.Text(values, "experience.zoomIn"),
            SiteInterfaceTextCatalog.Text(values, "experience.zoomOut"),
            SiteInterfaceTextCatalog.Text(values, "experience.of"),
            SiteInterfaceTextCatalog.Text(values, "experience.viewPublication"),
            SiteInterfaceTextCatalog.Text(values, "experience.relatedProjects"),
            SiteInterfaceTextCatalog.Text(values, "experience.viewProjectDetails"));

    public string? FormatPeriod(PublicExperienceView experience)
    {
        var start = ExperienceDuration.FormatMonthYear(experience.StartDate);
        var end = experience.IsCurrent
            ? Current
            : ExperienceDuration.FormatMonthYear(experience.EndDate);

        if (string.IsNullOrWhiteSpace(start))
            return string.IsNullOrWhiteSpace(end) ? null : end;

        return string.IsNullOrWhiteSpace(end)
            ? start
            : $"{start} — {end}";
    }

    public string? FormatCardDate(PublicExperienceView experience)
        => ExperienceDuration.FormatMonthYear(experience.EndDate ?? experience.StartDate);
}
