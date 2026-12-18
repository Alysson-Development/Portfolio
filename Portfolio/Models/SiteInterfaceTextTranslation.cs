namespace Portfolio.Models;

public class SiteInterfaceTextTranslation
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public int SiteLanguageId { get; set; }
    public SiteLanguage SiteLanguage { get; set; } = null!;
    public string Value { get; set; } = "";
}
