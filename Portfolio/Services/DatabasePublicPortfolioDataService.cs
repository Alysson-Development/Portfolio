using Portfolio.Models;

namespace Portfolio.Services;

public sealed class DatabasePublicPortfolioDataService(
    IPortfolioContentService content,
    ITechnologyAdminService technologies,
    ISiteLanguageService siteLanguages) : IPublicPortfolioDataService
{
    public Task<PublicHeroContent?> GetPublicHeroContentAsync(int? siteLanguageId, int? defaultLanguageId)
        => content.GetPublicHeroContentAsync(siteLanguageId, defaultLanguageId);

    public Task<IReadOnlyList<PublicSiteSection>> GetPublicSectionsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => content.GetPublicSectionsAsync(siteLanguageId, defaultLanguageId);

    public Task<IReadOnlyDictionary<string, string>> GetPublicInterfaceTextsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => content.GetPublicInterfaceTextsAsync(siteLanguageId, defaultLanguageId);

    public Task<IReadOnlyList<PublicNavigationItem>> GetPublicNavigationAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => content.GetPublicNavigationAsync(siteLanguageId, defaultLanguageId);

    public Task<AboutSectionView> GetAboutSectionAsync(int? siteLanguageId = null)
        => content.GetAboutSectionAsync(siteLanguageId);

    public Task<IReadOnlyList<ContactLinkView>> GetContactLinksAsync(int? siteLanguageId = null)
        => content.GetContactLinksAsync(siteLanguageId);

    public Task<List<Project>> GetProjectsAsync(int? siteLanguageId = null)
        => content.GetProjectsAsync(siteLanguageId);

    public Task<PublicProjectDetail?> GetProjectDetailsAsync(
        string? slug,
        int? siteLanguageId,
        int? defaultLanguageId)
        => content.GetProjectDetailsAsync(slug, siteLanguageId, defaultLanguageId);

    public Task<IReadOnlyList<PublicProjectCategory>> GetProjectCategoriesAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => content.GetProjectCategoriesAsync(siteLanguageId, defaultLanguageId);

    public Task<List<PublicExperienceView>> GetExperiencesAsync(int? siteLanguageId = null)
        => content.GetExperiencesAsync(siteLanguageId);

    public async Task<IReadOnlyList<SiteLanguage>> GetSiteLanguagesAsync()
        => (await siteLanguages.GetAllAsync())
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .ToList();

    public async Task<IReadOnlyList<PortfolioTechnologyGroup>> GetPortfolioTechnologyGroupsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
    {
        var languages = await GetSiteLanguagesAsync();
        var fallback = languages.FirstOrDefault(x => x.Id == defaultLanguageId)
            ?? languages.FirstOrDefault(x => x.IsDefault)
            ?? languages.FirstOrDefault();
        var selected = languages.FirstOrDefault(x => x.Id == siteLanguageId)
            ?? fallback;

        return selected is null
            ? []
            : await technologies.GetPortfolioTechnologyGroupsAsync(selected.Id);
    }
}
