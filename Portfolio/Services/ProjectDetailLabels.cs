namespace Portfolio.Services;

public sealed record ProjectDetailLabels(
    string Loading,
    string LoadError,
    string NotFoundTitle,
    string NotFoundMessage,
    string BackToProjects,
    string Period,
    string Current,
    string Gallery,
    string PreviousMedia,
    string NextMedia,
    string Of,
    string Image,
    string Video,
    string MediaUnavailable,
    string Description,
    string Technologies,
    string AccessProject,
    string Repository,
    string NoTechnologies,
    string ProjectInformation,
    string Home,
    string LanguageSelector,
    string ViewFullscreenImage,
    string CloseFullscreenImage,
    string ZoomIn,
    string ZoomOut)
{
    public static ProjectDetailLabels EmptyLabels { get; } =
        new("", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");

    public static ProjectDetailLabels From(IReadOnlyDictionary<string, string> values)
        => new(
            SiteInterfaceTextCatalog.Text(values, "projectDetails.loading"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.loadError"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.notFoundTitle"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.notFoundMessage"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.backToProjects"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.period"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.current"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.gallery"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.previousMedia"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.nextMedia"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.of"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.image"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.video"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.mediaUnavailable"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.description"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.technologies"),
            SiteInterfaceTextCatalog.AccessLabel(values, "projectDetails.access"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.repository"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.noTechnologies"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.information"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.home"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.languageSelector"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.viewFullscreenImage"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.closeFullscreenImage"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.zoomIn"),
            SiteInterfaceTextCatalog.Text(values, "projectDetails.zoomOut"));
}
