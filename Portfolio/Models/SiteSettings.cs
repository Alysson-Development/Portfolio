namespace Portfolio.Models;

public class SiteSettings
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ProfessionalTitle { get; set; } = "";
    public string Email { get; set; } = "";
    public string GithubUrl { get; set; } = "";
    public string LinkedInUrl { get; set; } = "";
    public string CvUrl { get; set; } = "";
    public string ProfileImage { get; set; } = "";

    // Keep prior schema columns mapped; public profile text uses translations and Asset relations.
    public string? DisplayName { get; set; }
    public int? LogoAssetId { get; set; }
    public Asset? LogoAsset { get; set; }
    public int? ProfileImageAssetId { get; set; }
    public Asset? ProfileImageAsset { get; set; }
    public int? ResumeAssetId { get; set; }
    public Asset? ResumeAsset { get; set; }
    public List<SiteSettingsTranslation> Translations { get; set; } = [];
}
