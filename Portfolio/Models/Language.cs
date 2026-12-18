namespace Portfolio.Models;

public class Language
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsNative { get; set; }
    public int Proficiency { get; set; }
    public int Order { get; set; }
    public string? GeneralLevel { get; set; }
    public string? Listening { get; set; }
    public string? Reading { get; set; }
    public string? Writing { get; set; }
    public string? Speaking { get; set; }
    public int? CertificateAssetId { get; set; }
    public Asset? CertificateAsset { get; set; }
    public List<LanguageTranslation> Translations { get; set; } = [];
}
