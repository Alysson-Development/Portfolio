namespace Portfolio.Services;

public sealed record AboutSectionLabels(
    string Loading,
    string LoadError,
    string EmptyState,
    string SoftSkillsHeading,
    string PersonalLanguagesHeading,
    string NativeLanguage,
    string ProfileImageAlt,
    string ViewLanguageDetails,
    string CloseDialog,
    string Proficiency,
    string GeneralLevel,
    string Listening,
    string Reading,
    string Writing,
    string Speaking,
    string ViewCertificate,
    string CertificateAvailable,
    string NoCertificate,
    string BasicLevel,
    string IntermediateLevel,
    string AdvancedLevel)
{
    public static AboutSectionLabels EmptyLabels { get; } =
        new("", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");

    public static AboutSectionLabels From(IReadOnlyDictionary<string, string> values)
        => new(
            SiteInterfaceTextCatalog.Text(values, "about.loading"),
            SiteInterfaceTextCatalog.Text(values, "about.loadError"),
            SiteInterfaceTextCatalog.Text(values, "about.emptyState"),
            SiteInterfaceTextCatalog.Text(values, "about.softSkillsHeading"),
            SiteInterfaceTextCatalog.Text(values, "about.personalLanguagesHeading"),
            SiteInterfaceTextCatalog.Text(values, "about.nativeLanguage"),
            SiteInterfaceTextCatalog.Text(values, "about.profileImageAlt"),
            SiteInterfaceTextCatalog.Text(values, "about.viewLanguageDetails"),
            SiteInterfaceTextCatalog.Text(values, "about.closeDialog"),
            SiteInterfaceTextCatalog.Text(values, "about.proficiency"),
            SiteInterfaceTextCatalog.Text(values, "about.generalLevel"),
            SiteInterfaceTextCatalog.Text(values, "about.listening"),
            SiteInterfaceTextCatalog.Text(values, "about.reading"),
            SiteInterfaceTextCatalog.Text(values, "about.writing"),
            SiteInterfaceTextCatalog.Text(values, "about.speaking"),
            SiteInterfaceTextCatalog.Text(values, "about.viewCertificate"),
            SiteInterfaceTextCatalog.Text(values, "about.certificateAvailable"),
            SiteInterfaceTextCatalog.Text(values, "about.noCertificate"),
            SiteInterfaceTextCatalog.Text(values, "about.basicLevel"),
            SiteInterfaceTextCatalog.Text(values, "about.intermediateLevel"),
            SiteInterfaceTextCatalog.Text(values, "about.advancedLevel"));

    public string FormatLevel(string? level)
    {
        var value = level?.Trim();
        return value?.ToUpperInvariant() switch
        {
            "BASIC" => BasicLevel,
            "INTERMEDIATE" => IntermediateLevel,
            "ADVANCED" => AdvancedLevel,
            _ => value ?? ""
        };
    }
}
