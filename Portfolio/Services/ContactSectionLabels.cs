namespace Portfolio.Services;

public sealed record ContactSectionLabels(
    string ContactTitle,
    string CopyEmail,
    string EmailCopied,
    string EmailCopyFailed,
    string DevelopedBy)
{
    public static ContactSectionLabels EmptyLabels { get; } = new("", "", "", "", "");

    public static ContactSectionLabels From(IReadOnlyDictionary<string, string> values)
        => new(
            SiteInterfaceTextCatalog.Text(values, "contact.title"),
            SiteInterfaceTextCatalog.Text(values, "contact.copyEmail"),
            SiteInterfaceTextCatalog.Text(values, "contact.emailCopied"),
            SiteInterfaceTextCatalog.Text(values, "contact.emailCopyFailed"),
            SiteInterfaceTextCatalog.Text(values, "contact.developedBy"));
}
