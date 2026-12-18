using Portfolio.Models;

namespace Portfolio.Services;

public interface IPublicPortfolioDataService
{
    Task<IReadOnlyList<SiteLanguage>> GetSiteLanguagesAsync();
    Task<PublicHeroContent?> GetPublicHeroContentAsync(int? siteLanguageId, int? defaultLanguageId);
    Task<IReadOnlyList<PublicSiteSection>> GetPublicSectionsAsync(int? siteLanguageId, int? defaultLanguageId);
    Task<IReadOnlyDictionary<string, string>> GetPublicInterfaceTextsAsync(int? siteLanguageId, int? defaultLanguageId);
    Task<IReadOnlyList<PublicNavigationItem>> GetPublicNavigationAsync(int? siteLanguageId, int? defaultLanguageId);
    Task<AboutSectionView> GetAboutSectionAsync(int? siteLanguageId = null);
    Task<IReadOnlyList<ContactLinkView>> GetContactLinksAsync(int? siteLanguageId = null);
    Task<List<Project>> GetProjectsAsync(int? siteLanguageId = null);
    Task<PublicProjectDetail?> GetProjectDetailsAsync(
        string? slug,
        int? siteLanguageId,
        int? defaultLanguageId);
    Task<IReadOnlyList<PublicProjectCategory>> GetProjectCategoriesAsync(
        int? siteLanguageId,
        int? defaultLanguageId);
    Task<List<PublicExperienceView>> GetExperiencesAsync(int? siteLanguageId = null);
    Task<IReadOnlyList<PortfolioTechnologyGroup>> GetPortfolioTechnologyGroupsAsync(
        int? siteLanguageId,
        int? defaultLanguageId);
}
