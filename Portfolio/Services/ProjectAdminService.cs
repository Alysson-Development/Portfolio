using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class ProjectAdminService(
    IDbContextFactory<PortfolioDbContext> contextFactory,
    IAssetService assetService) : IProjectAdminService
{
    private static readonly Regex SlugPattern = new("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public async Task<IReadOnlyList<ProjectCategoryEdit>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var categories = await db.ProjectCategories.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
        return categories.Select(ToEdit).ToList();
    }

    public async Task SaveCategoryAsync(ProjectCategoryEdit category, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);
        if (category.DisplayOrder < 0) throw new InvalidOperationException("Display order cannot be negative.");
        var slug = NormalizeSlug(category.Slug, "slug da categoria");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, languageIds) = await GetLanguageContextAsync(db, cancellationToken);
        ValidateLanguageIds(category.Translations.Keys, languageIds);
        if (string.IsNullOrWhiteSpace(category.Translations.GetValueOrDefault(defaultLanguageId)?.Name))
            throw new InvalidOperationException("Enter the category name in the default language.");
        if (await db.ProjectCategories.AnyAsync(x => x.Slug == slug && x.Id != category.Id, cancellationToken))
            throw new InvalidOperationException("This slug is already used by another category.");

        var entity = category.Id == 0
            ? new ProjectCategory()
            : await db.ProjectCategories.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == category.Id, cancellationToken)
                ?? throw new InvalidOperationException("The project category was not found.");
        entity.Slug = slug;
        entity.DisplayOrder = category.DisplayOrder;
        entity.IsActive = category.IsActive;
        if (category.Id == 0) db.ProjectCategories.Add(entity);

        foreach (var (languageId, translation) in category.Translations)
        {
            var row = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new ProjectCategoryTranslation { SiteLanguageId = languageId };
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
        var categories = await db.ProjectCategories.ToListAsync(cancellationToken);
        if (orderedCategoryIds.Count != categories.Count || orderedCategoryIds.Distinct().Count() != categories.Count
            || orderedCategoryIds.Any(id => categories.All(category => category.Id != id)))
            throw new InvalidOperationException("The project category order is invalid.");

        var byId = categories.ToDictionary(category => category.Id);
        for (var index = 0; index < orderedCategoryIds.Count; index++)
            byId[orderedCategoryIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var category = await db.ProjectCategories.SingleOrDefaultAsync(x => x.Id == categoryId, cancellationToken)
            ?? throw new InvalidOperationException("The project category was not found.");
        if (await db.Projects.AnyAsync(x => x.ProjectCategoryId == categoryId, cancellationToken))
            throw new InvalidOperationException("The category cannot be deleted while projects are associated with it.");
        db.ProjectCategories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProjectListItem>> GetProjectsAsync(int languageId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, _) = await GetLanguageContextAsync(db, cancellationToken);
        var projects = await db.Projects.AsNoTracking()
            .Where(x => x.Slug != null)
            .Include(x => x.Translations)
            .Include(x => x.ProjectCategory).ThenInclude(x => x!.Translations)
            .Include(x => x.Media).ThenInclude(x => x.Asset)
            .Include(x => x.ProjectTechnologies).ThenInclude(x => x.Technology).ThenInclude(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return projects.Select(project =>
        {
            var translation = PickTranslation(project.Translations, languageId, defaultLanguageId);
            var categoryTranslation = project.ProjectCategory is null
                ? null
                : PickTranslation(project.ProjectCategory.Translations, languageId, defaultLanguageId);
            var cover = MediaCoverSelector.ForProject(project.Media);
            return new ProjectListItem
            {
                Id = project.Id,
                Slug = project.Slug ?? "",
                Name = translation?.Name ?? "",
                Organization = translation?.Organization,
                CategoryName = categoryTranslation?.Name,
                CoverUrl = cover?.Asset?.BlobUrl,
                TechnologyCount = project.ProjectTechnologies.Count,
                DisplayOrder = project.DisplayOrder,
                IsFeatured = project.IsFeatured,
                IsPublished = project.IsPublished
            };
        }).ToList();
    }

    public async Task<ProjectEdit> GetProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var project = await ProjectQuery(db)
            .SingleOrDefaultAsync(x => x.Id == projectId && x.Slug != null, cancellationToken)
            ?? throw new InvalidOperationException("The project was not found.");
        var (defaultLanguageId, _) = await GetLanguageContextAsync(db, cancellationToken);
        var translations = project.Translations.ToDictionary(
            x => x.SiteLanguageId,
            x => new ProjectTranslationEdit
            {
                Name = x.Name,
                Organization = x.Organization,
                ShortDescription = x.ShortDescription
            });
        if (!translations.TryGetValue(defaultLanguageId, out var defaultTranslation))
        {
            defaultTranslation = new ProjectTranslationEdit();
            translations.Add(defaultLanguageId, defaultTranslation);
        }
        return new ProjectEdit
        {
            Id = project.Id,
            Slug = project.Slug ?? "",
            ProjectCategoryId = project.ProjectCategoryId,
            RepositoryUrl = project.RepositoryUrl,
            PlayUrl = project.PlayUrl,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            IsCurrent = project.IsCurrent,
            IsFeatured = project.IsFeatured,
            IsPublished = project.IsPublished,
            DisplayOrder = project.DisplayOrder,
            Translations = translations,
            ContentBlocks = project.ContentBlocks
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Select(x => new ProjectContentBlockEdit
                {
                    Id = x.Id,
                    DisplayOrder = x.DisplayOrder,
                    Translations = x.Translations.ToDictionary(
                        t => t.SiteLanguageId,
                        t => new ProjectContentBlockTranslationEdit { Title = t.Title, Content = t.Content })
                }).ToList(),
            Media = project.Media
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Select(CloneMedia).ToList(),
            TechnologyIds = project.ProjectTechnologies.Select(x => x.TechnologyId).Distinct().ToList()
        };
    }

    public async Task SaveProjectAsync(ProjectEdit input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.DisplayOrder < 0) throw new InvalidOperationException("Display order cannot be negative.");
        if (input.IsCurrent && !input.StartDate.HasValue)
            throw new InvalidOperationException("Enter a start date for an ongoing project.");
        if (!input.IsCurrent && input.StartDate.HasValue && input.EndDate.HasValue && input.EndDate < input.StartDate)
            throw new InvalidOperationException("The end date cannot be earlier than the start date.");

        var slug = NormalizeSlug(input.Slug, "slug do projeto");
        var repositoryUrl = NormalizeExternalUrl(input.RepositoryUrl, "Repository URL");
        var playUrl = NormalizeExternalUrl(input.PlayUrl, "URL do projeto");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, languageIds) = await GetLanguageContextAsync(db, cancellationToken);
        ValidateLanguageIds(input.Translations.Keys, languageIds);
        var defaultTranslation = input.Translations.GetValueOrDefault(defaultLanguageId);
        if (string.IsNullOrWhiteSpace(defaultTranslation?.Name))
            throw new InvalidOperationException("Enter the project name in the default language.");
        if (await db.Projects.AnyAsync(x => x.Slug == slug && x.Id != input.Id, cancellationToken))
            throw new InvalidOperationException("This slug is already used by another project.");
        if (input.ProjectCategoryId is int categoryId
            && !await db.ProjectCategories.AnyAsync(x => x.Id == categoryId, cancellationToken))
            throw new InvalidOperationException("The selected category does not exist.");
        if (input.Id == 0 && input.ProjectCategoryId is null)
            throw new InvalidOperationException("Select a category for the project.");

        var technologyIds = input.TechnologyIds.Distinct().ToArray();
        if (technologyIds.Length != 0)
        {
            var foundTechnologyCount = await db.Technologies.CountAsync(x => technologyIds.Contains(x.Id), cancellationToken);
            if (foundTechnologyCount != technologyIds.Length)
                throw new InvalidOperationException("One or more selected technologies do not exist.");
        }

        var entity = input.Id == 0
            ? new Project()
            : await ProjectQuery(db).SingleOrDefaultAsync(x => x.Id == input.Id, cancellationToken)
                ?? throw new InvalidOperationException("The project was not found.");
        var oldAssetIds = new HashSet<int>();

        var mediaDrafts = input.Media
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToList();
        var existingMedia = entity.Media.ToDictionary(x => x.Id);
        var requestedMediaIds = mediaDrafts.Where(x => x.Id > 0).Select(x => x.Id).ToArray();
        if (requestedMediaIds.Distinct().Count() != requestedMediaIds.Length
            || requestedMediaIds.Any(id => !existingMedia.ContainsKey(id)))
            throw new InvalidOperationException("The gallery contains invalid or duplicate media.");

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
        entity.Slug = slug;
        entity.ProjectCategoryId = input.ProjectCategoryId;
        entity.RepositoryUrl = repositoryUrl;
        entity.PlayUrl = playUrl;
        entity.StartDate = input.StartDate;
        entity.IsCurrent = input.IsCurrent;
        entity.EndDate = input.IsCurrent ? null : input.EndDate;
        entity.IsFeatured = input.IsFeatured;
        entity.IsPublished = input.IsPublished;
        entity.DisplayOrder = input.DisplayOrder;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        if (input.Id == 0)
        {
            entity.CreatedAt = DateTimeOffset.UtcNow;
            db.Projects.Add(entity);
        }

        foreach (var (languageId, translation) in input.Translations)
        {
            var row = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new ProjectTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(row);
            }
            row.Name = Limit(translation.Name.Trim(), 300);
            row.Organization = Limit(Clean(translation.Organization), 300);
            row.ShortDescription = Limit(Clean(translation.ShortDescription), 4000);
        }

        var contentBlocks = SyncContentBlocks(db, entity, input.ContentBlocks);
        foreach (var (languageId, blockDraft) in input.ContentBlocks.SelectMany(x => x.Translations.Select(t => (t.Key, Block: x))))
        {
            var block = contentBlocks[blockDraft];
            var translation = blockDraft.Translations[languageId];
            var row = block.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new ProjectContentBlockTranslation { SiteLanguageId = languageId };
                block.Translations.Add(row);
            }
            row.Title = Limit(Clean(translation.Title), 300);
            row.Content = Limit(translation.Content, 100_000);
        }

        foreach (var media in entity.Media.Where(x => x.Id > 0 && !requestedMediaIds.Contains(x.Id)).ToList())
        {
            if (media.AssetId.HasValue) oldAssetIds.Add(media.AssetId.Value);
            db.ProjectMedia.Remove(media);
            entity.Media.Remove(media);
        }

        for (var index = 0; index < mediaDrafts.Count; index++)
        {
            var draft = mediaDrafts[index];
            if (!Enum.IsDefined(draft.MediaType)) throw new InvalidOperationException("The gallery contains an invalid media type.");
            ProjectMedia media;
            if (draft.Id > 0)
            {
                media = existingMedia[draft.Id];
                if (media.AssetId.HasValue && media.AssetId != draft.AssetId)
                    oldAssetIds.Add(media.AssetId.Value);
            }
            else
            {
                media = new ProjectMedia { Project = entity };
                entity.Media.Add(media);
            }

            media.MediaType = draft.MediaType;
            media.DisplayOrder = index;
            media.Caption = Limit(Clean(draft.Caption), 500);
            if (draft.MediaType == MediaType.Image)
            {
                if (draft.AssetId is not int imageAssetId || !assets.TryGetValue(imageAssetId, out var asset))
                    throw new InvalidOperationException("Each image must reference a valid file.");
                media.AssetId = imageAssetId;
                media.Asset = asset;
                media.ExternalUrl = null;
            }
            else
            {
                if (draft.AssetId.HasValue) throw new InvalidOperationException("Videos cannot use image files.");
                if (!ExternalMediaValidator.TryNormalizeYouTubeUrl(draft.ExternalUrl, out var normalizedUrl))
                    throw new InvalidOperationException("Enter a valid HTTPS YouTube video URL.");
                media.AssetId = null;
                media.Asset = null;
                media.ExternalUrl = normalizedUrl;
            }
        }

        var requestedTechnologyIds = technologyIds.ToHashSet();
        foreach (var association in entity.ProjectTechnologies.Where(x => !requestedTechnologyIds.Contains(x.TechnologyId)).ToList())
        {
            db.ProjectTechnologies.Remove(association);
            entity.ProjectTechnologies.Remove(association);
        }
        var currentTechnologyIds = entity.ProjectTechnologies.Select(x => x.TechnologyId).ToHashSet();
        foreach (var technologyId in technologyIds.Where(x => !currentTechnologyIds.Contains(x)))
            entity.ProjectTechnologies.Add(new ProjectTechnology { Project = entity, TechnologyId = technologyId });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        input.Id = entity.Id;

        foreach (var assetId in oldAssetIds)
            await assetService.RequestDeletionAsync(assetId, cancellationToken);
    }

    public async Task ReorderProjectsAsync(IReadOnlyList<int> orderedProjectIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var projects = await db.Projects.Where(project => project.Slug != null).ToListAsync(cancellationToken);
        if (orderedProjectIds.Count != projects.Count || orderedProjectIds.Distinct().Count() != projects.Count
            || orderedProjectIds.Any(id => projects.All(project => project.Id != id)))
            throw new InvalidOperationException("The project order is invalid.");

        var byId = projects.ToDictionary(project => project.Id);
        for (var index = 0; index < orderedProjectIds.Count; index++)
            byId[orderedProjectIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var project = await ProjectQuery(db).SingleOrDefaultAsync(
                x => x.Id == projectId && x.Slug != null,
                cancellationToken)
            ?? throw new InvalidOperationException("The project was not found.");
        if (await db.ExperienceProjects.AnyAsync(x => x.ProjectId == projectId, cancellationToken))
            throw new InvalidOperationException("The project is associated with an experience. Remove the association before deleting it.");
        var assetIds = project.Media.Where(x => x.AssetId.HasValue).Select(x => x.AssetId!.Value).Distinct().ToArray();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.Projects.Remove(project);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        foreach (var assetId in assetIds)
            await assetService.RequestDeletionAsync(assetId, cancellationToken);
    }

    private static IQueryable<Project> ProjectQuery(PortfolioDbContext db) => db.Projects
        .Include(x => x.Translations)
        .Include(x => x.ContentBlocks).ThenInclude(x => x.Translations)
        .Include(x => x.Media).ThenInclude(x => x.Asset)
        .Include(x => x.ProjectTechnologies);

    private static Dictionary<ProjectContentBlockEdit, ProjectContentBlock> SyncContentBlocks(
        PortfolioDbContext db,
        Project project,
        IReadOnlyCollection<ProjectContentBlockEdit> drafts)
    {
        var existing = project.ContentBlocks.ToDictionary(x => x.Id);
        var requestedIds = drafts.Where(x => x.Id > 0).Select(x => x.Id).ToArray();
        if (requestedIds.Distinct().Count() != requestedIds.Length
            || requestedIds.Any(id => !existing.ContainsKey(id)))
            throw new InvalidOperationException("The description contains an invalid or duplicate block.");

        foreach (var block in project.ContentBlocks.Where(x => x.Id > 0 && !requestedIds.Contains(x.Id)).ToList())
        {
            db.ProjectContentBlocks.Remove(block);
            project.ContentBlocks.Remove(block);
        }

        var blocks = new Dictionary<ProjectContentBlockEdit, ProjectContentBlock>();
        var orderedDrafts = drafts.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToList();
        for (var index = 0; index < orderedDrafts.Count; index++)
        {
            var draft = orderedDrafts[index];
            if (draft.DisplayOrder < 0) throw new InvalidOperationException("Block order cannot be negative.");
            ProjectContentBlock block;
            if (draft.Id > 0)
            {
                block = existing[draft.Id];
            }
            else
            {
                block = new ProjectContentBlock { Project = project };
                project.ContentBlocks.Add(block);
            }
            block.DisplayOrder = index;
            blocks.Add(draft, block);
        }
        return blocks;
    }

    private static void ValidateContentBlocks(IEnumerable<ProjectContentBlockEdit> drafts, HashSet<int> languageIds)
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

    private static ProjectMedia CloneMedia(ProjectMedia media) => new()
    {
        Id = media.Id,
        ProjectId = media.ProjectId,
        MediaType = media.MediaType,
        AssetId = media.AssetId,
        Asset = media.Asset is null
            ? null
            : new Asset { Id = media.Asset.Id, BlobUrl = media.Asset.BlobUrl, Kind = media.Asset.Kind },
        ExternalUrl = media.ExternalUrl,
        Caption = media.Caption,
        DisplayOrder = media.DisplayOrder
    };

    private static ProjectCategoryEdit ToEdit(ProjectCategory category) => new()
    {
        Id = category.Id,
        Slug = category.Slug,
        DisplayOrder = category.DisplayOrder,
        IsActive = category.IsActive,
        Translations = category.Translations.ToDictionary(
            x => x.SiteLanguageId,
            x => new LocalizedTextEdit { Name = x.Name, Description = x.Description })
    };

    private static string NormalizeSlug(string? value, string fieldName)
    {
        var slug = value?.Trim().ToLowerInvariant() ?? "";
        if (slug.Length is < 1 or > 160 || !SlugPattern.IsMatch(slug))
            throw new InvalidOperationException($"Enter a {fieldName} using lowercase letters, numbers, and hyphens.");
        return slug;
    }

    private static string? NormalizeExternalUrl(string? value, string fieldName)
    {
        var input = Clean(value);
        if (input is null) return null;
        if (!Uri.TryCreate(input, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https")
            || string.IsNullOrWhiteSpace(uri.Host))
            throw new InvalidOperationException($"{fieldName} must be a valid HTTP or HTTPS URL.");
        var normalized = uri.AbsoluteUri;
        if (normalized.Length > 2000) throw new InvalidOperationException($"{fieldName} can contain up to 2,000 characters.");
        return normalized;
    }

    private static ProjectTranslation? PickTranslation(IEnumerable<ProjectTranslation> translations, int languageId, int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId);
        var fallback = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId);
        return !string.IsNullOrWhiteSpace(selected?.Name) ? selected : fallback ?? selected;
    }

    private static ProjectCategoryTranslation? PickTranslation(IEnumerable<ProjectCategoryTranslation> translations, int languageId, int defaultLanguageId)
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
            ?? throw new InvalidOperationException("Configure a default site language before managing projects.");
        return (defaultLanguage.Id, languages.Select(x => x.Id).ToHashSet());
    }

    private static void ValidateLanguageIds(IEnumerable<int> ids, HashSet<int> languageIds)
    {
        if (ids.Any(id => !languageIds.Contains(id)))
            throw new InvalidOperationException("A translation references a language that does not exist.");
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string Limit(string? value, int maxLength)
    {
        var text = value ?? "";
        if (text.Length > maxLength) throw new InvalidOperationException($"Text can contain up to {maxLength:N0} characters.");
        return text;
    }
}
