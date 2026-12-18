using Portfolio.Models;

namespace Portfolio.Services;

public sealed class GeneralSettingsEdit
{
    public int Id { get; set; }
    public int SiteLanguageId { get; set; }
    public string Email { get; set; } = "";
    public int? LogoAssetId { get; set; }
    public int? ProfileImageAssetId { get; set; }
    public int? ResumeAssetId { get; set; }
    public string? LogoUrl { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? ResumeUrl { get; set; }
    public string SiteName { get; set; } = "";
    public string? DisplayName { get; set; }
    public string? ProfessionalTitle { get; set; }
    public string? HeroTitle { get; set; }
    public string? HeroDescription { get; set; }
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
}
public sealed class SectionEdit
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string Route { get; set; } = "";
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; }
    public bool ShowInNavigation { get; set; }
    public bool IsProtected { get; set; }
    public int SiteLanguageId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? NavigationLabel { get; set; }
    public string? ResumeButtonLabel { get; set; }
}

public interface IGeneralAdminService
{
    Task<GeneralSettingsEdit> GetSettingsAsync(int languageId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GeneralSettingsEdit>> GetSettingsTranslationsAsync(CancellationToken cancellationToken = default);
    Task SaveSettingsAsync(GeneralSettingsEdit input, int languageId, CancellationToken cancellationToken = default);
    Task SaveSettingsTranslationsAsync(GeneralSettingsEdit input, IReadOnlyDictionary<int, GeneralSettingsEdit> translations, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SiteSection>> GetSectionsAsync(CancellationToken cancellationToken = default);
    Task<SectionEdit> GetSectionAsync(int id, int languageId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SectionEdit>> GetSectionTranslationsAsync(int id, CancellationToken cancellationToken = default);
    Task SaveSectionAsync(SectionEdit input, int languageId, CancellationToken cancellationToken = default);
    Task SaveSectionTranslationsAsync(SectionEdit input, IReadOnlyDictionary<int, SectionEdit> translations, CancellationToken cancellationToken = default);
    Task ReorderSectionsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default);
    Task<ThemeSettings> GetThemeAsync(CancellationToken cancellationToken = default);
    Task SaveThemeAsync(ThemeSettings theme, CancellationToken cancellationToken = default);
    Task ResetThemeAsync(CancellationToken cancellationToken = default);
    Task<FontSettings> GetFontsAsync(CancellationToken cancellationToken = default);
    Task SaveFontsAsync(FontSettings fonts, CancellationToken cancellationToken = default);
    Task<int> CountMissingSettingsTranslationsAsync(CancellationToken cancellationToken = default);
}
