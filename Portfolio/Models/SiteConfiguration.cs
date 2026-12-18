namespace Portfolio.Models;

public class SiteLanguage
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string NativeName { get; set; } = "";
    public bool IsDefault { get; set; }
    public bool IsEnabled { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public class SiteSettingsTranslation
{
    public int Id { get; set; }
    public int SiteSettingsId { get; set; }
    public SiteSettings SiteSettings { get; set; } = null!;
    public int SiteLanguageId { get; set; }
    public SiteLanguage SiteLanguage { get; set; } = null!;
    public string SiteName { get; set; } = "";
    public string? DisplayName { get; set; }
    public string? ProfessionalTitle { get; set; }
    public string? HeroTitle { get; set; }
    public string? HeroDescription { get; set; }
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
}

public class SiteSection
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string Route { get; set; } = "";
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool ShowInNavigation { get; set; } = true;
    public bool IsProtected { get; set; }
    public List<SiteSectionTranslation> Translations { get; set; } = [];
}

public class SiteSectionTranslation
{
    public int Id { get; set; }
    public int SiteSectionId { get; set; }
    public SiteSection SiteSection { get; set; } = null!;
    public int SiteLanguageId { get; set; }
    public SiteLanguage SiteLanguage { get; set; } = null!;
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? NavigationLabel { get; set; }
    public string? ResumeButtonLabel { get; set; }
}

public class ThemeSettings
{
    public int Id { get; set; }
    public string PrimaryColor1 { get; set; } = "#44210D";
    public string PrimaryColor2 { get; set; } = "#FFDCB5";
    public string PrimaryColor3 { get; set; } = "#C28239";
    public string FixedBlack { get; set; } = "#44210D";
    public string FixedWhite { get; set; } = "#FFDCB5";
}

public class FontSettings
{
    public int Id { get; set; }
    public int? HeadingFontAssetId { get; set; }
    public Asset? HeadingFontAsset { get; set; }
    public int? DescriptionFontAssetId { get; set; }
    public Asset? DescriptionFontAsset { get; set; }
    public string? HeadingFontFamily { get; set; }
    public string? DescriptionFontFamily { get; set; }
}
