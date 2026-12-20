using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class ExperienceAdminService(
    IDbContextFactory<PortfolioDbContext> contextFactory,
    IAssetService assetService,
    ILogger<ExperienceAdminService> logger) : IExperienceAdminService
{
    private static readonly Regex SlugPattern = new("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly HashSet<string> AllowedStatuses = new(["Planned", "Ongoing", "Completed"], StringComparer.Ordinal);

    public async Task<IReadOnlyList<ExperienceCategoryEdit>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var categories = await db.ExperienceCategories.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
        return categories.Select(ToEdit).ToList();
    }

    public async Task SaveCategoryAsync(ExperienceCategoryEdit category, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);
        if (category.DisplayOrder < 0)
            throw new InvalidOperationException("Display order cannot be negative.");
        var slug = NormalizeSlug(category.Slug);

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, languageIds) = await GetLanguageContextAsync(db, cancellationToken);
        ValidateLanguageIds(category.Translations.Keys, languageIds);
        if (string.IsNullOrWhiteSpace(category.Translations.GetValueOrDefault(defaultLanguageId)?.Name))
            throw new InvalidOperationException("Enter the category name in the default language.");
        if (await db.ExperienceCategories.AnyAsync(x => x.Slug == slug && x.Id != category.Id, cancellationToken))
            throw new InvalidOperationException("This slug is already used by another category.");

        var entity = category.Id == 0
            ? new ExperienceCategory()
            : await db.ExperienceCategories.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == category.Id, cancellationToken)
                ?? throw new InvalidOperationException("The experience category was not found.");

        entity.Slug = slug;
        entity.DisplayOrder = category.DisplayOrder;
        entity.IsActive = category.IsActive;
        if (category.Id == 0) db.ExperienceCategories.Add(entity);

        foreach (var (languageId, translation) in category.Translations)
        {
            var row = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new ExperienceCategoryTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(row);
            }
            row.Name = Limit(translation.Name.Trim(), 200);
            row.Description = Limit(Clean(translation.Description), 2000);
        }

        await db.SaveChangesAsync(cancellationToken);
        category.Id = entity.Id;
        category.Slug = entity.Slug;
    }

    public async Task ReorderCategoriesAsync(IReadOnlyList<int> orderedCategoryIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var categories = await db.ExperienceCategories.ToListAsync(cancellationToken);
        if (orderedCategoryIds.Count != categories.Count || orderedCategoryIds.Distinct().Count() != categories.Count
            || orderedCategoryIds.Any(id => categories.All(category => category.Id != id)))
            throw new InvalidOperationException("The experience category order is invalid.");

        var byId = categories.ToDictionary(category => category.Id);
        for (var index = 0; index < orderedCategoryIds.Count; index++)
            byId[orderedCategoryIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var category = await db.ExperienceCategories.SingleOrDefaultAsync(x => x.Id == categoryId, cancellationToken)
            ?? throw new InvalidOperationException("The experience category was not found.");
        if (await db.Experiences.AnyAsync(x => x.ExperienceCategoryId == categoryId, cancellationToken))
            throw new InvalidOperationException("The category cannot be deleted while experiences are associated with it.");

        db.ExperienceCategories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExperienceProjectPickerItem>> GetProjectOptionsAsync(
        int languageId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, _) = await GetLanguageContextAsync(db, cancellationToken);
        var projects = await db.Projects.AsNoTracking()
            .Where(x => x.Slug != null)
            .Include(x => x.Translations)
            .Include(x => x.ProjectCategory).ThenInclude(x => x!.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return projects.Select(project =>
        {
            var translation = PickTranslation(project.Translations, languageId, defaultLanguageId);
            var categoryTranslation = project.ProjectCategory is null
                ? null
                : PickTranslation(project.ProjectCategory.Translations, languageId, defaultLanguageId);
            return new ExperienceProjectPickerItem
            {
                Id = project.Id,
                Name = translation?.Name ?? "",
                CategoryName = categoryTranslation?.Name
            };
        }).ToList();
    }

    public async Task<IReadOnlyList<ExperienceListItem>> GetExperiencesAsync(
        int languageId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, _) = await GetLanguageContextAsync(db, cancellationToken);
        var experiences = await db.Experiences.AsNoTracking()
            .Include(x => x.Translations)
            .Include(x => x.ExperienceCategory).ThenInclude(x => x!.Translations)
            .Include(x => x.Media).ThenInclude(x => x.Asset)
            .Include(x => x.ExperienceProjects)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return experiences.Select(experience =>
        {
            var translation = PickTranslation(experience.Translations, languageId, defaultLanguageId);
            var categoryTranslation = experience.ExperienceCategory is null
                ? null
                : PickTranslation(experience.ExperienceCategory.Translations, languageId, defaultLanguageId);
            var cover = MediaCoverSelector.ForExperience(experience.Media);
            return new ExperienceListItem
            {
                Id = experience.Id,
                Name = translation?.Name ?? "(unnamed)",
                Institution = translation?.Institution,
                CategoryName = categoryTranslation?.Name,
                StartDate = experience.StartDate,
                EndDate = experience.EndDate,
                Status = experience.Status ?? "Planned",
                DisplayOrder = experience.DisplayOrder,
                IsPublished = experience.IsPublished,
                ProjectCount = experience.ExperienceProjects.Count,
                CoverUrl = cover?.Asset?.BlobUrl
            };
        }).ToList();
    }

    public async Task<ExperienceEdit> GetExperienceAsync(int experienceId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var experience = await ExperienceQuery(db)
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == experienceId, cancellationToken)
            ?? throw new InvalidOperationException("The experience was not found.");

        return new ExperienceEdit
        {
            Id = experience.Id,
            ExperienceCategoryId = experience.ExperienceCategoryId,
            StartDate = experience.StartDate,
            EndDate = experience.EndDate,
            Status = experience.Status ?? "Planned",
            ExternalUrl = experience.LinkedInUrl,
            DisplayOrder = experience.DisplayOrder,
            IsPublished = experience.IsPublished,
            Translations = experience.Translations.ToDictionary(
                x => x.SiteLanguageId,
                x => new ExperienceTranslationEdit
                {
                    Name = x.Name,
                    Institution = x.Institution,
                    ShortDescription = x.ShortDescription
                }),
            ContentBlocks = experience.ContentBlocks
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Select(x => new ExperienceContentBlockEdit
                {
                    Id = x.Id,
                    DisplayOrder = x.DisplayOrder,
                    Translations = x.Translations.ToDictionary(
                        t => t.SiteLanguageId,
                        t => new ExperienceContentBlockTranslationEdit { Title = t.Title, Content = t.Content })
                }).ToList(),
            Media = experience.Media
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Select(CloneMedia).ToList(),
            ProjectIds = experience.ExperienceProjects.Select(x => x.ProjectId).Distinct().ToList()
        };
    }

    public async Task<IReadOnlyList<string>> SaveExperienceAsync(
        ExperienceEdit input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.DisplayOrder < 0)
            throw new InvalidOperationException("Display order cannot be negative.");
        if (input.StartDate.HasValue && input.EndDate.HasValue && input.EndDate < input.StartDate)
            throw new InvalidOperationException("The end date cannot be earlier than the start date.");

        var status = NormalizeStatus(input.Status);
        var externalUrl = NormalizeExternalUrl(input.ExternalUrl);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, languageIds) = await GetLanguageContextAsync(db, cancellationToken);
        ValidateLanguageIds(input.Translations.Keys, languageIds);
        var defaultTranslation = input.Translations.GetValueOrDefault(defaultLanguageId);
        if (string.IsNullOrWhiteSpace(defaultTranslation?.Name))
            throw new InvalidOperationException("Enter the experience name in the default language.");
        if (input.ExperienceCategoryId is not int categoryId
            || !await db.ExperienceCategories.AnyAsync(x => x.Id == categoryId, cancellationToken))
            throw new InvalidOperationException("Select an existing experience category.");

        var projectIds = input.ProjectIds.Distinct().ToArray();
        if (projectIds.Length > 0
            && await db.Projects.CountAsync(x => projectIds.Contains(x.Id), cancellationToken) != projectIds.Length)
            throw new InvalidOperationException("One or more selected projects do not exist.");

        var entity = input.Id == 0
            ? new Experience()
            : await ExperienceQuery(db).SingleOrDefaultAsync(x => x.Id == input.Id, cancellationToken)
                ?? throw new InvalidOperationException("The experience was not found.");
        var oldAssetIds = new HashSet<int>();
        var mediaDrafts = input.Media.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToList();
        var existingMedia = entity.Media.ToDictionary(x => x.Id);
        var requestedMediaIds = mediaDrafts.Where(x => x.Id > 0).Select(x => x.Id).ToArray();
        if (requestedMediaIds.Distinct().Count() != requestedMediaIds.Length
            || requestedMediaIds.Any(id => !existingMedia.ContainsKey(id)))
            throw new InvalidOperationException("The gallery contains invalid or duplicate media.");

        foreach (var draft in mediaDrafts)
        {
            if (!Enum.IsDefined(draft.MediaType))
                throw new InvalidOperationException("The gallery contains an invalid media type.");
            if (draft.MediaType == MediaType.YouTube
                && (draft.AssetId.HasValue || !ExternalMediaValidator.TryNormalizeYouTubeUrl(draft.ExternalUrl, out _)))
                throw new InvalidOperationException("Enter a valid HTTPS YouTube video URL.");
            if (draft.MediaType == MediaType.Image && !draft.AssetId.HasValue)
                throw new InvalidOperationException("Each image must reference a valid file.");
        }

        var assetIds = mediaDrafts
            .Where(x => x.MediaType == MediaType.Image && x.AssetId.HasValue)
            .Select(x => x.AssetId!.Value)
            .Distinct()
            .ToArray();
        var assets = assetIds.Length == 0
            ? new Dictionary<int, Asset>()
            : await db.Assets.Where(x => assetIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);
        if (assets.Count != assetIds.Length
            || assets.Values.Any(x => x.Kind != AssetKind.Image || x.DeletionStatus != AssetDeletionStatus.Active))
            throw new InvalidOperationException("The gallery contains a missing or inactive image.");

        ValidateContentBlocks(input.ContentBlocks, languageIds);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        entity.ExperienceCategoryId = categoryId;
        entity.StartDate = input.StartDate;
        entity.EndDate = input.EndDate;
        entity.Status = status;
        entity.LinkedInUrl = externalUrl;
        entity.DisplayOrder = input.DisplayOrder;
        entity.IsPublished = input.IsPublished;
        if (input.Id == 0) db.Experiences.Add(entity);

        foreach (var (languageId, translation) in input.Translations)
        {
            var row = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new ExperienceTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(row);
            }
            row.Name = Limit(translation.Name?.Trim(), 300);
            row.Institution = Limit(Clean(translation.Institution), 300);
            row.ShortDescription = Limit(Clean(translation.ShortDescription), 4000);
        }

        var contentBlocks = SyncContentBlocks(db, entity, input.ContentBlocks);
        foreach (var blockDraft in input.ContentBlocks)
        {
            var block = contentBlocks[blockDraft];
            foreach (var (languageId, translation) in blockDraft.Translations)
            {
                var row = block.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
                if (row is null)
                {
                    row = new ExperienceContentBlockTranslation { SiteLanguageId = languageId };
                    block.Translations.Add(row);
                }
                row.Title = Limit(Clean(translation.Title), 300);
                row.Content = Limit(translation.Content, 100_000);
            }
        }

        foreach (var media in entity.Media.Where(x => x.Id > 0 && !requestedMediaIds.Contains(x.Id)).ToList())
        {
            if (media.AssetId.HasValue) oldAssetIds.Add(media.AssetId.Value);
            db.ExperienceMedia.Remove(media);
            entity.Media.Remove(media);
        }

        for (var index = 0; index < mediaDrafts.Count; index++)
        {
            var draft = mediaDrafts[index];
            ExperienceMedia media;
            if (draft.Id > 0)
            {
                media = existingMedia[draft.Id];
                if (media.AssetId.HasValue && media.AssetId != draft.AssetId)
                    oldAssetIds.Add(media.AssetId.Value);
            }
            else
            {
                media = new ExperienceMedia { Experience = entity };
                entity.Media.Add(media);
            }

            media.MediaType = draft.MediaType;
            media.DisplayOrder = index;
            media.Caption = Limit(Clean(draft.Caption), 500);
            if (draft.MediaType == MediaType.Image)
            {
                var imageAssetId = draft.AssetId!.Value;
                media.AssetId = imageAssetId;
                media.Asset = assets[imageAssetId];
                media.ExternalUrl = null;
            }
            else
            {
                ExternalMediaValidator.TryNormalizeYouTubeUrl(draft.ExternalUrl, out var normalizedUrl);
                media.AssetId = null;
                media.Asset = null;
                media.ExternalUrl = normalizedUrl;
            }
        }

        SyncProjects(db, entity, projectIds);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        input.Id = entity.Id;

        return await CleanupAssetsAsync(oldAssetIds, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> DeleteExperienceAsync(int experienceId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var experience = await ExperienceQuery(db).SingleOrDefaultAsync(x => x.Id == experienceId, cancellationToken)
            ?? throw new InvalidOperationException("The experience was not found.");
        var assetIds = experience.Media.Where(x => x.AssetId.HasValue).Select(x => x.AssetId!.Value).Distinct().ToHashSet();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.Experiences.Remove(experience);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await CleanupAssetsAsync(assetIds, cancellationToken);
    }

    public async Task ReorderExperiencesAsync(IReadOnlyList<int> orderedExperienceIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var experiences = await db.Experiences.ToListAsync(cancellationToken);
        if (orderedExperienceIds.Count != experiences.Count || orderedExperienceIds.Distinct().Count() != experiences.Count
            || orderedExperienceIds.Any(id => experiences.All(experience => experience.Id != id)))
            throw new InvalidOperationException("The experience order is invalid.");

        var byId = experiences.ToDictionary(experience => experience.Id);
        for (var index = 0; index < orderedExperienceIds.Count; index++)
            byId[orderedExperienceIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<string>> CleanupAssetsAsync(
        IEnumerable<int> assetIds,
        CancellationToken cancellationToken)
    {
        var warnings = new List<string>();
        foreach (var assetId in assetIds.Distinct())
        {
            try
            {
                var result = await assetService.RequestDeletionAsync(assetId, cancellationToken);
                if (result.RetryScheduled)
                    warnings.Add("The change was saved, but one media file is still pending deletion.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Experience changes were persisted, but cleanup for asset {AssetId} failed.", assetId);
                warnings.Add("The change was saved, but a media file could not be cleaned up.");
            }
        }
        return warnings.Distinct().ToArray();
    }

    private static IQueryable<Experience> ExperienceQuery(PortfolioDbContext db) => db.Experiences
        .Include(x => x.Translations)
        .Include(x => x.ContentBlocks).ThenInclude(x => x.Translations)
        .Include(x => x.Media).ThenInclude(x => x.Asset)
        .Include(x => x.ExperienceProjects);

    private static Dictionary<ExperienceContentBlockEdit, ExperienceContentBlock> SyncContentBlocks(
        PortfolioDbContext db,
        Experience experience,
        IReadOnlyCollection<ExperienceContentBlockEdit> drafts)
    {
        var existing = experience.ContentBlocks.ToDictionary(x => x.Id);
        var requestedIds = drafts.Where(x => x.Id > 0).Select(x => x.Id).ToArray();
        if (requestedIds.Distinct().Count() != requestedIds.Length
            || requestedIds.Any(id => !existing.ContainsKey(id)))
            throw new InvalidOperationException("The description contains an invalid or duplicate block.");

        foreach (var block in experience.ContentBlocks.Where(x => x.Id > 0 && !requestedIds.Contains(x.Id)).ToList())
        {
            db.ExperienceContentBlocks.Remove(block);
            experience.ContentBlocks.Remove(block);
        }

        var blocks = new Dictionary<ExperienceContentBlockEdit, ExperienceContentBlock>();
        var orderedDrafts = drafts.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToList();
        for (var index = 0; index < orderedDrafts.Count; index++)
        {
            var draft = orderedDrafts[index];
            if (draft.DisplayOrder < 0)
                throw new InvalidOperationException("Block order cannot be negative.");
            ExperienceContentBlock block;
            if (draft.Id > 0)
            {
                block = existing[draft.Id];
            }
            else
            {
                block = new ExperienceContentBlock { Experience = experience };
                experience.ContentBlocks.Add(block);
            }
            block.DisplayOrder = index;
            blocks.Add(draft, block);
        }
        return blocks;
    }

    private static void SyncProjects(
        PortfolioDbContext db,
        Experience experience,
        IReadOnlyCollection<int> projectIds)
    {
        var requestedIds = projectIds.ToHashSet();
        foreach (var association in experience.ExperienceProjects.Where(x => !requestedIds.Contains(x.ProjectId)).ToList())
        {
            db.ExperienceProjects.Remove(association);
            experience.ExperienceProjects.Remove(association);
        }
        var currentIds = experience.ExperienceProjects.Select(x => x.ProjectId).ToHashSet();
        foreach (var projectId in requestedIds.Where(id => !currentIds.Contains(id)))
            experience.ExperienceProjects.Add(new ExperienceProject { Experience = experience, ProjectId = projectId });
    }

    private static void ValidateContentBlocks(IEnumerable<ExperienceContentBlockEdit> drafts, HashSet<int> languageIds)
    {
        foreach (var draft in drafts)
        {
            ValidateLanguageIds(draft.Translations.Keys, languageIds);
            foreach (var translation in draft.Translations.Values)
            {
                if (translation.Content.Length > 100_000)
                    throw new InvalidOperationException("Each block can contain up to 100,000 characters.");
            }
        }
    }

    private static ExperienceMedia CloneMedia(ExperienceMedia media) => new()
    {
        Id = media.Id,
        ExperienceId = media.ExperienceId,
        MediaType = media.MediaType,
        AssetId = media.AssetId,
        Asset = media.Asset is null
            ? null
            : new Asset { Id = media.Asset.Id, BlobUrl = media.Asset.BlobUrl, Kind = media.Asset.Kind },
        ExternalUrl = media.ExternalUrl,
        Caption = media.Caption,
        DisplayOrder = media.DisplayOrder
    };

    private static ExperienceCategoryEdit ToEdit(ExperienceCategory category) => new()
    {
        Id = category.Id,
        Slug = category.Slug,
        DisplayOrder = category.DisplayOrder,
        IsActive = category.IsActive,
        Translations = category.Translations.ToDictionary(
            x => x.SiteLanguageId,
            x => new LocalizedTextEdit { Name = x.Name, Description = x.Description })
    };

    private static ExperienceTranslation? PickTranslation(
        IEnumerable<ExperienceTranslation> translations,
        int languageId,
        int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId);
        var fallback = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId);
        return !string.IsNullOrWhiteSpace(selected?.Name) ? selected : fallback ?? selected;
    }

    private static ExperienceCategoryTranslation? PickTranslation(
        IEnumerable<ExperienceCategoryTranslation> translations,
        int languageId,
        int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId);
        var fallback = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId);
        return !string.IsNullOrWhiteSpace(selected?.Name) ? selected : fallback ?? selected;
    }

    private static ProjectTranslation? PickTranslation(IEnumerable<ProjectTranslation> translations, int languageId, int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId);
        var fallback = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId);
        return !string.IsNullOrWhiteSpace(selected?.Name) ? selected : fallback ?? selected;
    }

    private static ProjectCategoryTranslation? PickTranslation(
        IEnumerable<ProjectCategoryTranslation> translations,
        int languageId,
        int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId);
        var fallback = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId);
        return !string.IsNullOrWhiteSpace(selected?.Name) ? selected : fallback ?? selected;
    }

    private static async Task<(int DefaultLanguageId, HashSet<int> LanguageIds)> GetLanguageContextAsync(
        PortfolioDbContext db,
        CancellationToken cancellationToken)
    {
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguage = languages.SingleOrDefault(x => x.IsDefault)
            ?? throw new InvalidOperationException("Configure a default site language before managing experiences.");
        return (defaultLanguage.Id, languages.Select(x => x.Id).ToHashSet());
    }

    private static void ValidateLanguageIds(IEnumerable<int> ids, HashSet<int> languageIds)
    {
        if (ids.Any(id => !languageIds.Contains(id)))
            throw new InvalidOperationException("A translation references a language that does not exist.");
    }

    private static string NormalizeSlug(string? value)
    {
        var slug = value?.Trim().ToLowerInvariant() ?? "";
        if (slug.Length is < 1 or > 160 || !SlugPattern.IsMatch(slug))
            throw new InvalidOperationException("Enter a slug using lowercase letters, numbers, and hyphens.");
        return slug;
    }

    private static string NormalizeStatus(string? value)
    {
        var status = value?.Trim() switch
        {
            "Planned" or "planned" => "Planned",
            "Ongoing" or "ongoing" => "Ongoing",
            "Completed" or "completed" => "Completed",
            _ => ""
        };
        if (!AllowedStatuses.Contains(status))
            throw new InvalidOperationException("Select a valid experience status.");
        return status;
    }

    private static string? NormalizeExternalUrl(string? value)
    {
        var input = Clean(value);
        if (input is null) return null;
        if (!Uri.TryCreate(input, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https")
            || string.IsNullOrWhiteSpace(uri.Host))
            throw new InvalidOperationException("The external URL must be a valid HTTP or HTTPS URL.");
        var normalized = uri.AbsoluteUri;
        if (normalized.Length > 2000)
            throw new InvalidOperationException("The external URL can contain up to 2,000 characters.");
        return normalized;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string Limit(string? value, int maxLength)
    {
        var text = value ?? "";
        if (text.Length > maxLength)
            throw new InvalidOperationException($"Text can contain up to {maxLength:N0} characters.");
        return text;
    }
}
