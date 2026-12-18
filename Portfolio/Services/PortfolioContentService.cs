using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public class PortfolioContentService(
    IDbContextFactory<PortfolioDbContext> factory,
    ILogger<PortfolioContentService> logger) : IPortfolioContentService
{
    public async Task<AboutSectionView> GetAboutSectionAsync(int? siteLanguageId = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var siteLanguages = await db.SiteLanguages.AsNoTracking().ToListAsync();
        var defaultLanguageId = siteLanguages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? siteLanguages.OrderBy(x => x.DisplayOrder).Select(x => (int?)x.Id).FirstOrDefault();
        var languageId = siteLanguageId is int selected && siteLanguages.Any(x => x.Id == selected)
            ? selected
            : defaultLanguageId;

        var aboutSettings = await db.AboutSettings.AsNoTracking()
            .Include(x => x.ProfileAsset)
            .SingleOrDefaultAsync();
        var blocks = await db.AboutContentBlocks.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync();
        var summaryBlock = blocks.FirstOrDefault();
        var summaryTranslation = summaryBlock is null
            ? null
            : PickTranslation(summaryBlock.Translations, languageId, defaultLanguageId);
        var summaryFallback = summaryBlock is null
            ? null
            : PickTranslation(summaryBlock.Translations, defaultLanguageId, defaultLanguageId);
        var summary = FirstNonBlank(summaryTranslation?.Content, summaryFallback?.Content);
        var detailBlocks = blocks.Skip(1)
            .Select(block =>
            {
                var translation = PickTranslation(block.Translations, languageId, defaultLanguageId);
                var fallback = PickTranslation(block.Translations, defaultLanguageId, defaultLanguageId);
                return new AboutContentBlockView
                {
                    Title = FirstNonBlank(translation?.Title, fallback?.Title),
                    Content = FirstNonBlank(translation?.Content, fallback?.Content) ?? ""
                };
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Title) || !string.IsNullOrWhiteSpace(x.Content))
            .ToList();

        var skills = await db.SoftSkills.AsNoTracking()
            .Where(x => x.IsActive)
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync();
        var softSkills = skills.Select(skill =>
        {
            var translation = PickTranslation(skill.Translations, languageId, defaultLanguageId);
            var fallback = PickTranslation(skill.Translations, defaultLanguageId, defaultLanguageId);
            return new SoftSkillView
            {
                Name = FirstNonBlank(translation?.Name, fallback?.Name) ?? "",
                Description = FirstNonBlank(translation?.Description, fallback?.Description)
            };
        }).Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToList();

        var personalLanguages = await db.Languages.AsNoTracking()
            .Include(x => x.Translations)
            .Include(x => x.CertificateAsset)
            .Where(x => x.Translations.Any())
            .OrderBy(x => x.Order).ThenBy(x => x.Id)
            .ToListAsync();
        var languageViews = personalLanguages.Select(personalLanguage =>
        {
            var translation = PickTranslation(personalLanguage.Translations, languageId, defaultLanguageId);
            var fallback = PickTranslation(personalLanguage.Translations, defaultLanguageId, defaultLanguageId);
            var level = NormalizeLevel(personalLanguage.GeneralLevel);
            return new PersonalLanguageView
            {
                Name = FirstNonBlank(translation?.Name, fallback?.Name) ?? "",
                IsNative = personalLanguage.IsNative,
                GeneralLevel = level,
                Listening = NormalizeLevel(personalLanguage.Listening),
                Reading = NormalizeLevel(personalLanguage.Reading),
                Writing = NormalizeLevel(personalLanguage.Writing),
                Speaking = NormalizeLevel(personalLanguage.Speaking),
                CertificateUrl = personalLanguage.CertificateAsset?.BlobUrl,
                Proficiency = LevelPercent(level)
            };
        }).Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToList();

        return new AboutSectionView
        {
            Title = "About",
            ProfileImageUrl = GetPublicImageUrl(aboutSettings?.ProfileAsset),
            SummaryTitle = FirstNonBlank(summaryTranslation?.Title, summaryFallback?.Title),
            Summary = summary,
            ContentBlocks = detailBlocks,
            SoftSkills = softSkills,
            Languages = languageViews
        };
    }

    public async Task<IReadOnlyList<ContactLinkView>> GetContactLinksAsync(int? siteLanguageId = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync();
        var defaultLanguageId = languages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? languages.OrderBy(x => x.DisplayOrder).Select(x => (int?)x.Id).FirstOrDefault();
        var languageId = siteLanguageId is int selected && languages.Any(x => x.Id == selected)
            ? selected
            : defaultLanguageId;
        var contacts = await db.ContactLinks.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync();

        var result = new List<ContactLinkView>();
        foreach (var contact in contacts.Where(x => x.IsVisible))
        {
            var name = PickContactName(contact.Translations, languageId, defaultLanguageId);
            if (string.IsNullOrWhiteSpace(name))
                continue;
            if (!ContactDestinationValidator.TryNormalize(contact.Url, out var url, out _))
            {
                logger.LogWarning("Contact link {ContactLinkId} has an invalid destination and was omitted.", contact.Id);
                continue;
            }

            result.Add(new ContactLinkView
            {
                Id = contact.Id,
                Name = name,
                IconUrl = PublicProjectUrls.NormalizeResourceUrl(contact.Icon),
                Url = url,
                DisplayOrder = contact.DisplayOrder
            });
        }

        return result;
    }

    private static string? PickContactName(
        IEnumerable<ContactLinkTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected.Name;

        var fallback = defaultLanguageId is int fallbackId
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallbackId)
            : null;
        if (!string.IsNullOrWhiteSpace(fallback?.Name))
            return fallback.Name;
        return rows.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.Name))?.Name;
    }

    public async Task<PublicHeroContent?> GetPublicHeroContentAsync(int? siteLanguageId, int? defaultLanguageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages
            .AsNoTracking()
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
        var fallbackLanguageId = ResolveDefaultLanguageId(languages, defaultLanguageId);
        var selectedLanguageId = ResolveLanguageId(languages, siteLanguageId, fallbackLanguageId);
        var settings = await db.SiteSettings
            .AsNoTracking()
            .Include(x => x.Translations)
            .Include(x => x.LogoAsset)
            .Include(x => x.ProfileImageAsset)
            .Include(x => x.ResumeAsset)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync();

        if (settings is null)
            return null;

        var selected = settings.Translations.FirstOrDefault(x => x.SiteLanguageId == selectedLanguageId);
        var fallback = settings.Translations.FirstOrDefault(x => x.SiteLanguageId == fallbackLanguageId);

        return new PublicHeroContent(
            FirstNonBlank(selected?.SiteName, fallback?.SiteName),
            FirstNonBlank(selected?.DisplayName, fallback?.DisplayName),
            FirstNonBlank(
                selected?.HeroTitle,
                fallback?.HeroTitle,
                selected?.ProfessionalTitle,
                fallback?.ProfessionalTitle),
            FirstNonBlank(selected?.HeroDescription, fallback?.HeroDescription),
            GetPublicResumeUrl(settings),
            GetPublicImageUrl(settings.LogoAsset),
            GetPublicImageUrl(settings.ProfileImageAsset));
    }

    public async Task<IReadOnlyList<PublicSiteSection>> GetPublicSectionsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages
            .AsNoTracking()
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
        var fallbackLanguageId = ResolveDefaultLanguageId(languages, defaultLanguageId);
        var selectedLanguageId = ResolveLanguageId(languages, siteLanguageId, fallbackLanguageId);
        var sections = await db.SiteSections
            .AsNoTracking()
            .Where(x => x.IsVisible
                && SiteSectionCatalog.Keys.Contains(x.Key))
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync();

        var result = new List<PublicSiteSection>(sections.Count);
        foreach (var section in sections)
        {
            var definition = SiteSectionCatalog.Sections.Single(x => x.Key == section.Key);
            var selected = section.Translations.FirstOrDefault(x => x.SiteLanguageId == selectedLanguageId);
            var fallback = section.Translations.FirstOrDefault(x => x.SiteLanguageId == fallbackLanguageId);
            var title = FirstNonBlank(
                selected?.Title,
                fallback?.Title,
                definition.Title)!;
            var navigationLabel = string.Equals(section.Key, "hero", StringComparison.Ordinal)
                ? FirstNonBlank(selected?.NavigationLabel, fallback?.NavigationLabel) ?? ""
                : FirstNonBlank(
                    selected?.NavigationLabel,
                    selected?.Title,
                    fallback?.NavigationLabel,
                    fallback?.Title,
                    definition.NavigationLabel)!;

            result.Add(new PublicSiteSection(
                section.Key,
                definition.Route,
                title,
                FirstNonBlank(selected?.Description, fallback?.Description) ?? "",
                navigationLabel,
                FirstNonBlank(selected?.ResumeButtonLabel, fallback?.ResumeButtonLabel) ?? "",
                section.DisplayOrder,
                section.ShowInNavigation));
        }

        return result;
    }

    public async Task<IReadOnlyDictionary<string, string>> GetPublicInterfaceTextsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages
            .AsNoTracking()
            .Where(language => language.IsEnabled)
            .OrderBy(language => language.DisplayOrder)
            .ToListAsync();
        var fallbackLanguageId = ResolveDefaultLanguageId(languages, defaultLanguageId);
        var selectedLanguageId = ResolveLanguageId(languages, siteLanguageId, fallbackLanguageId);
        var storedValues = await db.SiteInterfaceTextTranslations
            .AsNoTracking()
            .Where(translation => translation.SiteLanguageId == selectedLanguageId
                || translation.SiteLanguageId == fallbackLanguageId)
            .ToListAsync();

        return SiteInterfaceTextCatalog.Definitions.ToDictionary(
            definition => definition.Key,
            definition => FirstNonBlank(
                storedValues.FirstOrDefault(value =>
                    value.Key == definition.Key && value.SiteLanguageId == selectedLanguageId)?.Value,
                storedValues.FirstOrDefault(value =>
                    value.Key == definition.Key && value.SiteLanguageId == fallbackLanguageId)?.Value) ?? "",
            StringComparer.Ordinal);
    }

    public async Task<IReadOnlyList<PublicNavigationItem>> GetPublicNavigationAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => (await GetPublicSectionsAsync(siteLanguageId, defaultLanguageId))
            .Where(x => x.ShowInNavigation)
            .Select(x => new PublicNavigationItem(x.Route, x.NavigationLabel))
            .ToList();

    public async Task<List<Project>> GetProjectsAsync(int? siteLanguageId = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync();
        var defaultLanguageId = languages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? languages.OrderBy(x => x.DisplayOrder).Select(x => (int?)x.Id).FirstOrDefault();
        var languageId = siteLanguageId is int selected && languages.Any(x => x.Id == selected)
            ? selected
            : defaultLanguageId;

        var projects = await db.Projects
            .AsNoTracking()
            .Where(x => x.IsPublished
                && x.Slug != null
                && (x.ProjectCategoryId == null || x.ProjectCategory!.IsActive))
            .Include(x => x.Translations)
            .Include(x => x.ProjectCategory)
            .ThenInclude(x => x!.Translations)
            .Include(x => x.Media).ThenInclude(x => x.Asset)
            .Include(x => x.ProjectTechnologies)
            .ThenInclude(x => x.Technology)
            .ThenInclude(x => x!.Translations)
            .Include(x => x.ProjectTechnologies)
            .ThenInclude(x => x.Technology)
            .ThenInclude(x => x!.IconAsset)
            .OrderByDescending(x => x.IsFeatured)
            .ThenBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync();

        return projects.Select(project =>
        {
            var translation = PickTranslation(project.Translations, languageId, defaultLanguageId);
            var fallback = PickTranslation(project.Translations, defaultLanguageId, defaultLanguageId);
            project.Name = FirstNonBlank(translation?.Name, fallback?.Name) ?? "";
            project.Organization = FirstNonBlank(translation?.Organization, fallback?.Organization) ?? "";
            project.Description = FirstNonBlank(translation?.ShortDescription, fallback?.ShortDescription) ?? "";
            project.Url = project.PlayUrl ?? project.RepositoryUrl;
            project.Order = project.DisplayOrder;
            project.Image = GetPublicProjectCoverUrl(project) ?? "";
            var categoryTranslation = project.ProjectCategory?.Translations
                .FirstOrDefault(x => x.SiteLanguageId == languageId);
            var fallbackCategoryTranslation = project.ProjectCategory?.Translations
                .FirstOrDefault(x => x.SiteLanguageId == defaultLanguageId);
            project.CategoryName = FirstNonBlank(
                categoryTranslation?.Name,
                fallbackCategoryTranslation?.Name);
            foreach (var relation in project.ProjectTechnologies)
            {
                var technologyTranslation = PickTranslation(
                    relation.Technology.Translations,
                    languageId,
                    defaultLanguageId);
                relation.Technology.Name = technologyTranslation?.Name ?? "";
                relation.Technology.Icon = GetPublicImageUrl(relation.Technology.IconAsset) ?? "";
            }

            return project;
        })
        .Where(x => !string.IsNullOrWhiteSpace(x.Name))
        .ToList();
    }

    public async Task<IReadOnlyList<PublicProjectCategory>> GetProjectCategoriesAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync();
        var fallbackLanguageId = ResolveDefaultLanguageId(languages, defaultLanguageId);
        var languageId = ResolveLanguageId(languages, siteLanguageId, fallbackLanguageId);

        var categories = await db.ProjectCategories
            .AsNoTracking()
            .Where(category => category.IsActive
                && category.Projects.Any(project => project.IsPublished && project.Slug != null))
            .Include(category => category.Translations)
            .OrderBy(category => category.DisplayOrder)
            .ThenBy(category => category.Id)
            .ToListAsync();

        return categories
            .Select(category =>
            {
                var translation = PickTranslation(category.Translations, languageId, fallbackLanguageId);
                var fallback = PickTranslation(category.Translations, fallbackLanguageId, fallbackLanguageId);
                return new PublicProjectCategory(
                    category.Id,
                    category.Slug,
                    FirstNonBlank(translation?.Name, fallback?.Name) ?? "",
                    category.DisplayOrder);
            })
            .Where(category => !string.IsNullOrWhiteSpace(category.Name))
            .ToList();
    }

    public async Task<PublicProjectDetail?> GetProjectDetailsAsync(
        string? slug,
        int? siteLanguageId,
        int? defaultLanguageId)
    {
        if (!PublicProjectRoutes.IsValidSlug(slug))
            return null;

        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync();
        var fallbackLanguageId = ResolveDefaultLanguageId(languages, defaultLanguageId);
        var languageId = ResolveLanguageId(languages, siteLanguageId, fallbackLanguageId);

        var project = await db.Projects
            .AsNoTracking()
            .AsSplitQuery()
            .Where(item => item.Slug == slug
                && item.IsPublished
                && (item.ProjectCategoryId == null || item.ProjectCategory!.IsActive))
            .Include(item => item.Translations)
            .Include(item => item.ProjectCategory)
                .ThenInclude(category => category!.Translations)
            .Include(item => item.ContentBlocks)
                .ThenInclude(block => block.Translations)
            .Include(item => item.Media)
                .ThenInclude(media => media.Asset)
            .Include(item => item.ProjectTechnologies)
                .ThenInclude(relation => relation.Technology)
                .ThenInclude(technology => technology!.Translations)
            .Include(item => item.ProjectTechnologies)
                .ThenInclude(relation => relation.Technology)
                .ThenInclude(technology => technology!.IconAsset)
            .Include(item => item.ProjectTechnologies)
                .ThenInclude(relation => relation.Technology)
                .ThenInclude(technology => technology!.TechnologyArea)
                .ThenInclude(area => area!.Translations)
            .SingleOrDefaultAsync();

        if (project is null)
            return null;

        var translation = PickTranslation(project.Translations, languageId, fallbackLanguageId);
        var fallback = PickTranslation(project.Translations, fallbackLanguageId, fallbackLanguageId);
        var name = FirstNonBlank(translation?.Name, fallback?.Name);
        if (string.IsNullOrWhiteSpace(name))
            return null;

        var categoryTranslation = project.ProjectCategory is null
            ? null
            : PickTranslation(project.ProjectCategory.Translations, languageId, fallbackLanguageId);
        var fallbackCategoryTranslation = project.ProjectCategory is null
            ? null
            : PickTranslation(project.ProjectCategory.Translations, fallbackLanguageId, fallbackLanguageId);

        var contentBlocks = project.ContentBlocks
            .OrderBy(block => block.DisplayOrder)
            .ThenBy(block => block.Id)
            .Select(block =>
            {
                var selectedBlock = PickTranslation(block.Translations, languageId, fallbackLanguageId);
                var fallbackBlock = PickTranslation(block.Translations, fallbackLanguageId, fallbackLanguageId);
                return new PublicProjectContentBlock(
                    FirstNonBlank(selectedBlock?.Title, fallbackBlock?.Title),
                    FirstNonBlank(selectedBlock?.Content, fallbackBlock?.Content) ?? "",
                    block.DisplayOrder);
            })
            .Where(block => !string.IsNullOrWhiteSpace(block.Title) || !string.IsNullOrWhiteSpace(block.Content))
            .ToList();

        var media = new List<PublicProjectMedia>();
        foreach (var item in project.Media.OrderBy(item => item.DisplayOrder).ThenBy(item => item.Id))
        {
            if (item.MediaType == MediaType.Image
                && item.Asset is { Kind: AssetKind.Image, DeletionStatus: AssetDeletionStatus.Active })
            {
                var source = PublicProjectUrls.NormalizeResourceUrl(item.Asset.BlobUrl);
                if (source is not null)
                    media.Add(new PublicProjectMedia(item.MediaType, source, item.Caption, item.DisplayOrder));
            }
            else if (item.MediaType == MediaType.YouTube
                && ExternalMediaValidator.TryNormalizeYouTubeEmbedUrl(item.ExternalUrl, out var embedUrl))
            {
                media.Add(new PublicProjectMedia(item.MediaType, embedUrl, item.Caption, item.DisplayOrder));
            }
        }

        var technologies = new List<PublicProjectTechnology>();
        foreach (var relation in project.ProjectTechnologies.OrderBy(item => item.Technology.DisplayOrder)
                     .ThenBy(item => item.Technology.Id))
        {
            var technology = relation.Technology;
            if (!technology.IsActive || technology.TechnologyArea is not { IsActive: true })
                continue;

            var technologyTranslation = PickTranslation(technology.Translations, languageId, fallbackLanguageId);
            var technologyFallback = PickTranslation(technology.Translations, fallbackLanguageId, fallbackLanguageId);
            var technologyName = FirstNonBlank(technologyTranslation?.Name, technologyFallback?.Name);
            if (string.IsNullOrWhiteSpace(technologyName))
                continue;

            var areaTranslation = PickTranslation(technology.TechnologyArea.Translations, languageId, fallbackLanguageId);
            var areaFallback = PickTranslation(
                technology.TechnologyArea.Translations,
                fallbackLanguageId,
                fallbackLanguageId);
            technologies.Add(new PublicProjectTechnology(
                technology.Id,
                technologyName,
                FirstNonBlank(technologyTranslation?.Description, technologyFallback?.Description),
                FirstNonBlank(areaTranslation?.Name, areaFallback?.Name),
                GetPublicImageUrl(technology.IconAsset)));
        }

        return new PublicProjectDetail(
            project.Id,
            project.Slug!,
            name,
            FirstNonBlank(translation?.Organization, fallback?.Organization),
            FirstNonBlank(categoryTranslation?.Name, fallbackCategoryTranslation?.Name),
            project.Type,
            project.StartDate,
            project.EndDate,
            FirstNonBlank(translation?.ShortDescription, fallback?.ShortDescription),
            PublicProjectUrls.NormalizeExternalHttpUrl(project.PlayUrl),
            PublicProjectUrls.NormalizeExternalHttpUrl(project.RepositoryUrl),
            media,
            contentBlocks,
            technologies);
    }

    public async Task<List<PublicExperienceView>> GetExperiencesAsync(int? siteLanguageId = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync();
        var defaultLanguageId = languages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? languages.OrderBy(x => x.DisplayOrder).Select(x => (int?)x.Id).FirstOrDefault();
        var languageId = siteLanguageId is int selected && languages.Any(x => x.Id == selected)
            ? selected
            : defaultLanguageId;

        var experiences = await db.Experiences
            .AsNoTracking()
            .AsSplitQuery()
            .Where(x => x.IsPublished
                && (x.ExperienceCategoryId == null || x.ExperienceCategory!.IsActive))
            .Include(x => x.Translations)
            .Include(x => x.ContentBlocks).ThenInclude(x => x.Translations)
            .Include(x => x.ExperienceCategory).ThenInclude(x => x!.Translations)
            .Include(x => x.Media).ThenInclude(x => x.Asset)
            .Include(x => x.ExperienceProjects)
                .ThenInclude(relation => relation.Project)
                .ThenInclude(project => project.Translations)
            .Include(x => x.ExperienceProjects)
                .ThenInclude(relation => relation.Project)
                .ThenInclude(project => project.ProjectCategory)
                .ThenInclude(category => category!.Translations)
            .Include(x => x.ExperienceProjects)
                .ThenInclude(relation => relation.Project)
                .ThenInclude(project => project.Media)
                .ThenInclude(media => media.Asset)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync();

        return experiences.Select(experience =>
        {
            var translation = PickTranslation(experience.Translations, languageId, defaultLanguageId);
            var fallback = PickTranslation(experience.Translations, defaultLanguageId, defaultLanguageId);
            var contentBlocks = experience.ContentBlocks
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Select(block => new
                {
                    block.DisplayOrder,
                    Selected = PickTranslation(block.Translations, languageId, defaultLanguageId),
                    Fallback = PickTranslation(block.Translations, defaultLanguageId, defaultLanguageId)
                })
                .Select(x => new PublicExperienceContentBlock(
                    FirstNonBlank(x.Selected?.Title, x.Fallback?.Title),
                    FirstNonBlank(x.Selected?.Content, x.Fallback?.Content) ?? "",
                    x.DisplayOrder))
                .Where(block => !string.IsNullOrWhiteSpace(block.Title)
                    || !string.IsNullOrWhiteSpace(block.Content))
                .ToList();
            var details = string.Join(
                $"{Environment.NewLine}{Environment.NewLine}",
                contentBlocks.Select(block => string.IsNullOrWhiteSpace(block.Title)
                    ? block.Content
                    : string.IsNullOrWhiteSpace(block.Content)
                        ? block.Title
                        : $"{block.Title}{Environment.NewLine}{block.Content}"));

            var categoryTranslation = experience.ExperienceCategory is null
                ? null
                : PickTranslation(experience.ExperienceCategory.Translations, languageId, defaultLanguageId);
            var fallbackCategoryTranslation = experience.ExperienceCategory is null
                ? null
                : PickTranslation(experience.ExperienceCategory.Translations, defaultLanguageId, defaultLanguageId);
            var images = experience.Media
                .Where(item => item.MediaType == MediaType.Image)
                .OrderBy(item => item.DisplayOrder)
                .ThenBy(item => item.Id)
                .Select(item =>
                {
                    var source = GetPublicImageUrl(item.Asset);
                    return source is null
                        ? null
                        : new PublicExperienceMedia(source, item.Caption, item.DisplayOrder);
                })
                .Where(image => image is not null)
                .Select(image => image!)
                .ToList();
            var experienceCoverUrl = images.FirstOrDefault()?.Source;
            var relatedProjects = new List<PublicRelatedProject>();

            foreach (var related in experience.ExperienceProjects
                         .Select(relation => relation.Project)
                         .Where(project => project.IsPublished
                             && project.Slug != null
                             && (project.ProjectCategoryId == null
                                 || project.ProjectCategory is { IsActive: true }))
                         .OrderBy(project => project.DisplayOrder)
                         .ThenBy(project => project.Id))
            {
                if (!PublicProjectRoutes.IsValidSlug(related.Slug))
                    continue;

                var relatedTranslation = PickTranslation(related.Translations, languageId, defaultLanguageId);
                var relatedFallback = PickTranslation(related.Translations, defaultLanguageId, defaultLanguageId);
                var relatedName = FirstNonBlank(relatedTranslation?.Name, relatedFallback?.Name);
                if (string.IsNullOrWhiteSpace(relatedName))
                    continue;

                var relatedCategoryTranslation = related.ProjectCategory is null
                    ? null
                    : PickTranslation(related.ProjectCategory.Translations, languageId, defaultLanguageId);
                var relatedCategoryFallback = related.ProjectCategory is null
                    ? null
                    : PickTranslation(related.ProjectCategory.Translations, defaultLanguageId, defaultLanguageId);
                var coverUrl = GetPublicProjectCoverUrl(related);

                relatedProjects.Add(new PublicRelatedProject(
                    related.Id,
                    related.Slug!,
                    relatedName,
                    FirstNonBlank(relatedCategoryTranslation?.Name, relatedCategoryFallback?.Name),
                    FirstNonBlank(relatedTranslation?.ShortDescription, relatedFallback?.ShortDescription),
                    coverUrl));
            }

            return new PublicExperienceView(
                experience.Id,
                FirstNonBlank(translation?.Name, fallback?.Name) ?? "",
                FirstNonBlank(translation?.Institution, fallback?.Institution) ?? "",
                experience.StartDate,
                experience.EndDate,
                string.Equals(experience.Status, "Ongoing", StringComparison.OrdinalIgnoreCase),
                FirstNonBlank(translation?.ShortDescription, fallback?.ShortDescription),
                details,
                experience.DisplayOrder,
                FirstNonBlank(categoryTranslation?.Name, fallbackCategoryTranslation?.Name),
                experienceCoverUrl)
            {
                CategoryId = experience.ExperienceCategoryId,
                PostUrl = PublicProjectUrls.NormalizeExternalHttpUrl(experience.LinkedInUrl),
                ContentBlocks = contentBlocks,
                Images = images,
                RelatedProjects = relatedProjects
            };
        })
        .Where(x => !string.IsNullOrWhiteSpace(x.Position))
        .ToList();
    }

    public async Task<int[]> GetCountsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();

        var projects = await db.Projects.CountAsync(x => x.IsPublished && x.Slug != null);
        var experiences = await db.Experiences.CountAsync(x => x.IsPublished);
        var technologies = await db.Technologies.CountAsync(x =>
            x.IsActive
            && x.IsPortfolioTechnology
            && x.TechnologyArea != null
            && x.TechnologyArea.IsActive);

        return [projects, experiences, technologies];
    }

    private static AboutContentBlockTranslation? PickTranslation(
        IEnumerable<AboutContentBlockTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id ? rows.SingleOrDefault(x => x.SiteLanguageId == id) : null;
        if (!string.IsNullOrWhiteSpace(selected?.Title) || !string.IsNullOrWhiteSpace(selected?.Content))
            return selected;
        return defaultLanguageId is int fallback ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback) : null;
    }

    private static ProjectTranslation? PickTranslation(
        IEnumerable<ProjectTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static ProjectCategoryTranslation? PickTranslation(
        IEnumerable<ProjectCategoryTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static ExperienceCategoryTranslation? PickTranslation(
        IEnumerable<ExperienceCategoryTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static ProjectContentBlockTranslation? PickTranslation(
        IEnumerable<ProjectContentBlockTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Title) || !string.IsNullOrWhiteSpace(selected?.Content))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static TechnologyTranslation? PickTranslation(
        IEnumerable<TechnologyTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static TechnologyAreaTranslation? PickTranslation(
        IEnumerable<TechnologyAreaTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static ExperienceTranslation? PickTranslation(
        IEnumerable<ExperienceTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static ExperienceContentBlockTranslation? PickTranslation(
        IEnumerable<ExperienceContentBlockTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id
            ? rows.SingleOrDefault(x => x.SiteLanguageId == id)
            : null;
        if (!string.IsNullOrWhiteSpace(selected?.Title) || !string.IsNullOrWhiteSpace(selected?.Content))
            return selected;
        return defaultLanguageId is int fallback
            ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback)
            : null;
    }

    private static SoftSkillTranslation? PickTranslation(
        IEnumerable<SoftSkillTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id ? rows.SingleOrDefault(x => x.SiteLanguageId == id) : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name)) return selected;
        return defaultLanguageId is int fallback ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback) : null;
    }

    private static LanguageTranslation? PickTranslation(
        IEnumerable<LanguageTranslation> translations,
        int? languageId,
        int? defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = languageId is int id ? rows.SingleOrDefault(x => x.SiteLanguageId == id) : null;
        if (!string.IsNullOrWhiteSpace(selected?.Name)) return selected;
        return defaultLanguageId is int fallback ? rows.SingleOrDefault(x => x.SiteLanguageId == fallback) : null;
    }

    private static string NormalizeLevel(string? value)
    {
        var normalized = value?.Trim();
        if (string.Equals(normalized, "Advanced", StringComparison.OrdinalIgnoreCase)) return "Advanced";
        if (string.Equals(normalized, "Intermediate", StringComparison.OrdinalIgnoreCase)) return "Intermediate";
        if (string.Equals(normalized, "Basic", StringComparison.OrdinalIgnoreCase)) return "Basic";
        return "";
    }

    private static int LevelPercent(string level) => level switch
    {
        "Advanced" => 100,
        "Intermediate" => 66,
        "Basic" => 33,
        _ => 0
    };

    private static int? ResolveDefaultLanguageId(IReadOnlyCollection<SiteLanguage> languages, int? requestedDefaultId)
        => requestedDefaultId is int id && languages.Any(x => x.Id == id)
            ? id
            : languages.FirstOrDefault(x => x.IsDefault)?.Id
              ?? languages.OrderBy(x => x.DisplayOrder).Select(x => (int?)x.Id).FirstOrDefault();

    private static int? ResolveLanguageId(
        IReadOnlyCollection<SiteLanguage> languages,
        int? requestedLanguageId,
        int? fallbackLanguageId)
        => requestedLanguageId is int id && languages.Any(x => x.Id == id)
            ? id
            : fallbackLanguageId;

    private static string? FirstNonBlank(params string?[] values)
        => values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();

    private static string? GetPublicImageUrl(Asset? asset)
        => asset is { Kind: AssetKind.Image, DeletionStatus: AssetDeletionStatus.Active }
            ? PublicProjectUrls.NormalizeResourceUrl(asset.BlobUrl)
            : null;

    private static string? GetPublicProjectCoverUrl(Project project)
        => project.Media
            .Where(item => item.MediaType == MediaType.Image)
            .OrderBy(item => item.DisplayOrder)
            .ThenBy(item => item.Id)
            .Select(item => GetPublicImageUrl(item.Asset))
            .FirstOrDefault(url => url is not null);

    private static string? GetPublicResumeUrl(SiteSettings settings)
    {
        string? value;
        if (settings.ResumeAsset is { } asset)
        {
            if (asset.Kind != AssetKind.Document || asset.DeletionStatus != AssetDeletionStatus.Active)
                return null;

            value = asset.BlobUrl;
        }
        else return null;

        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri))
            return uri.Scheme == Uri.UriSchemeHttps ? value : null;

        return value.StartsWith("/", StringComparison.Ordinal)
            && !value.StartsWith("//", StringComparison.Ordinal)
            && !value.Contains('\\')
            && !value.Any(char.IsControl)
                ? value
                : null;
    }

}