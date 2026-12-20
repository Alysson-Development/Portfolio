using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class TechnologyAdminService(
    IDbContextFactory<PortfolioDbContext> contextFactory,
    IAssetService assetService) : ITechnologyAdminService
{
    public async Task<IReadOnlyList<TechnologyAreaEdit>> GetAreasAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var areas = await db.TechnologyAreas.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
        return areas.Select(ToEdit).ToList();
    }

    public async Task SaveAreaAsync(TechnologyAreaEdit area, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(area);
        if (area.DisplayOrder < 0) throw new InvalidOperationException("Display order cannot be negative.");
        if (area.Icon?.Length > 200) throw new InvalidOperationException("The icon can contain up to 200 characters.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, languageIds) = await GetLanguageContextAsync(db, cancellationToken);
        await ValidateLanguageIdsAsync(db, area.Translations.Keys, languageIds, cancellationToken);
        var defaultName = area.Translations.GetValueOrDefault(defaultLanguageId)?.Name.Trim();
        if (string.IsNullOrWhiteSpace(defaultName)) throw new InvalidOperationException("Enter the area name in the default language.");

        var entity = area.Id == 0
            ? new TechnologyArea()
            : await db.TechnologyAreas.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == area.Id, cancellationToken)
                ?? throw new InvalidOperationException("The technology area was not found.");

        entity.Icon = Clean(area.Icon);
        entity.DisplayOrder = area.DisplayOrder;
        entity.IsActive = area.IsActive;
        if (area.Id == 0) db.TechnologyAreas.Add(entity);

        foreach (var (languageId, translation) in area.Translations)
        {
            var row = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new TechnologyAreaTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(row);
            }
            row.Name = Limit(translation.Name.Trim(), 200);
            row.Description = Limit(Clean(translation.Description), 2000);
        }

        await db.SaveChangesAsync(cancellationToken);
        area.Id = entity.Id;
    }

    public async Task ReorderAreasAsync(IReadOnlyList<int> orderedAreaIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var areas = await db.TechnologyAreas.ToListAsync(cancellationToken);
        if (orderedAreaIds.Count != areas.Count || orderedAreaIds.Distinct().Count() != areas.Count
            || orderedAreaIds.Any(id => areas.All(area => area.Id != id)))
            throw new InvalidOperationException("The technology group order is invalid.");

        var byId = areas.ToDictionary(area => area.Id);
        for (var index = 0; index < orderedAreaIds.Count; index++)
            byId[orderedAreaIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAreaAsync(int areaId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var area = await db.TechnologyAreas.SingleOrDefaultAsync(x => x.Id == areaId, cancellationToken)
            ?? throw new InvalidOperationException("The technology area was not found.");
        if (await db.Technologies.AnyAsync(x => x.TechnologyAreaId == areaId, cancellationToken))
            throw new InvalidOperationException("The area cannot be deleted while technologies are associated with it.");

        db.TechnologyAreas.Remove(area);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TechnologyEdit>> GetTechnologiesAsync(int languageId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, _) = await GetLanguageContextAsync(db, cancellationToken);
        var technologies = await db.Technologies.AsNoTracking()
            .Where(x => x.TechnologyAreaId != null)
            .Include(x => x.Translations)
            .Include(x => x.TechnologyArea).ThenInclude(x => x!.Translations)
            .Include(x => x.IconAsset)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return technologies.Select(x => ToEdit(x, languageId, defaultLanguageId)).ToList();
    }

    public async Task SaveTechnologyAsync(TechnologyEdit technology, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(technology);
        if (technology.DisplayOrder < 0) throw new InvalidOperationException("Display order cannot be negative.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, languageIds) = await GetLanguageContextAsync(db, cancellationToken);
        await ValidateLanguageIdsAsync(db, technology.Translations.Keys, languageIds, cancellationToken);
        var defaultTranslation = technology.Translations.GetValueOrDefault(defaultLanguageId);
        if (string.IsNullOrWhiteSpace(defaultTranslation?.Name)) throw new InvalidOperationException("Enter the technology name in the default language.");
        if (technology.TechnologyAreaId is null)
            throw new InvalidOperationException("Select an area for the technology.");

        var normalizedUrl = NormalizeExternalUrl(technology.Url, "URL da tecnologia");
        TechnologyArea? area = null;
        if (technology.TechnologyAreaId is int areaId)
        {
            area = await db.TechnologyAreas.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == areaId, cancellationToken)
                ?? throw new InvalidOperationException("The selected area does not exist.");
        }

        var entity = technology.Id == 0
            ? new Technology()
            : await db.Technologies.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == technology.Id, cancellationToken)
                ?? throw new InvalidOperationException("The technology was not found.");
        var oldIconAssetId = entity.IconAssetId;

        Asset? iconAsset = null;
        if (technology.IconAssetId is int iconAssetId)
        {
            iconAsset = await db.Assets.SingleOrDefaultAsync(x => x.Id == iconAssetId, cancellationToken)
                ?? throw new InvalidOperationException("The icon file was not found.");
            if (iconAsset.Kind != AssetKind.Image || iconAsset.DeletionStatus != AssetDeletionStatus.Active)
                throw new InvalidOperationException("The selected file is not an active image.");
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        entity.TechnologyAreaId = area?.Id;
        entity.IconAssetId = iconAsset?.Id;
        entity.Icon = Limit(iconAsset?.BlobUrl ?? Clean(technology.IconUrl), 2000);
        entity.Url = normalizedUrl;
        entity.DisplayOrder = technology.DisplayOrder;
        entity.IsActive = technology.IsActive;
        entity.IsPortfolioTechnology = technology.IsPortfolioTechnology;
        if (technology.Id == 0) db.Technologies.Add(entity);

        foreach (var (languageId, translation) in technology.Translations)
        {
            var row = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (row is null)
            {
                row = new TechnologyTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(row);
            }
            row.Name = Limit(translation.Name.Trim(), 200);
            row.Description = Limit(Clean(translation.Description), 4000);
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        technology.Id = entity.Id;

        if (oldIconAssetId.HasValue && oldIconAssetId != entity.IconAssetId)
            await assetService.RequestDeletionAsync(oldIconAssetId.Value, cancellationToken);
    }

    public async Task ReorderTechnologiesAsync(
        int technologyAreaId,
        IReadOnlyList<int> orderedTechnologyIds,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var technologies = await db.Technologies
            .Where(item => item.TechnologyAreaId == technologyAreaId)
            .ToListAsync(cancellationToken);
        if (orderedTechnologyIds.Count != technologies.Count
            || orderedTechnologyIds.Distinct().Count() != technologies.Count
            || orderedTechnologyIds.Any(id => technologies.All(item => item.Id != id)))
            throw new InvalidOperationException("The technology order is invalid.");

        var byId = technologies.ToDictionary(item => item.Id);
        for (var index = 0; index < orderedTechnologyIds.Count; index++)
            byId[orderedTechnologyIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteTechnologyAsync(int technologyId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entity = await db.Technologies.SingleOrDefaultAsync(x => x.Id == technologyId, cancellationToken)
            ?? throw new InvalidOperationException("The technology was not found.");
        if (await db.ProjectTechnologies.AnyAsync(x => x.TechnologyId == technologyId, cancellationToken)
            || await db.WorkExperienceTechnologies.AnyAsync(x => x.TechnologyId == technologyId, cancellationToken))
            throw new InvalidOperationException("The technology is associated with projects or experiences. Remove the associations before deleting it.");

        var iconAssetId = entity.IconAssetId;
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.Technologies.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        if (iconAssetId.HasValue)
            await assetService.RequestDeletionAsync(iconAssetId.Value, cancellationToken);
    }

    public async Task<IReadOnlyList<Technology>> GetTechnologyPickerItemsAsync(int languageId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var (defaultLanguageId, _) = await GetLanguageContextAsync(db, cancellationToken);
        var items = await db.Technologies.AsNoTracking()
            .Where(x => x.TechnologyAreaId != null)
            .Include(x => x.Translations)
            .Include(x => x.TechnologyArea).ThenInclude(x => x!.Translations)
            .Include(x => x.IconAsset)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return items.Select(x => new Technology
        {
            Id = x.Id,
            TechnologyAreaId = x.TechnologyAreaId,
            Name = LocalizedName(x.Translations, languageId, defaultLanguageId),
            Category = x.TechnologyArea is null
                ? ""
                : LocalizedName(x.TechnologyArea.Translations, languageId, defaultLanguageId),
            Icon = x.IconAsset?.BlobUrl ?? x.Icon,
            Url = x.Url,
            Order = x.DisplayOrder,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive,
            IsPortfolioTechnology = x.IsPortfolioTechnology,
            Translations = x.Translations
                .Where(translation =>
                    translation.SiteLanguageId == languageId
                    || translation.SiteLanguageId == defaultLanguageId)
                .ToList()
        }).ToList();
    }

    public async Task<IReadOnlyList<PortfolioTechnologyGroup>> GetPortfolioTechnologyGroupsAsync(
        int languageId,
        CancellationToken cancellationToken = default)
    {
        var items = (await GetTechnologyPickerItemsAsync(languageId, cancellationToken)).ToList();
        var areas = (await GetAreasAsync(cancellationToken)).ToDictionary(x => x.Id);

        return items
            .Where(x => x.IsActive
                        && x.IsPortfolioTechnology
                        && x.TechnologyAreaId is int areaId
                        && areas.TryGetValue(areaId, out var area)
                        && area.IsActive)
            .GroupBy(x => $"area:{x.TechnologyAreaId}")
            .Select(group =>
            {
                var first = group.First();
                var area = first.TechnologyAreaId is int areaId && areas.TryGetValue(areaId, out var foundArea)
                    ? foundArea
                    : null;
                return new PortfolioTechnologyGroup
                {
                    Name = string.IsNullOrWhiteSpace(first.Category) ? "" : first.Category,
                    DisplayOrder = area?.DisplayOrder ?? group.Min(x => x.DisplayOrder),
                    Technologies = group.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToList()
                };
            })
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private static TechnologyAreaEdit ToEdit(TechnologyArea area) => new()
    {
        Id = area.Id,
        Icon = area.Icon,
        DisplayOrder = area.DisplayOrder,
        IsActive = area.IsActive,
        Translations = area.Translations.ToDictionary(
            x => x.SiteLanguageId,
            x => new LocalizedTextEdit { Name = x.Name, Description = x.Description })
    };

    private static TechnologyEdit ToEdit(Technology technology, int languageId, int defaultLanguageId) => new()
    {
        Id = technology.Id,
        TechnologyAreaId = technology.TechnologyAreaId,
        IconAssetId = technology.IconAssetId,
        IconUrl = technology.IconAsset?.BlobUrl ?? technology.Icon,
        Url = technology.Url,
        DisplayOrder = technology.DisplayOrder,
        IsActive = technology.IsActive,
        IsPortfolioTechnology = technology.IsPortfolioTechnology,
        Translations = technology.Translations.ToDictionary(
            x => x.SiteLanguageId,
            x => new LocalizedTextEdit { Name = x.Name, Description = x.Description }),
        Name = LocalizedName(technology.Translations, languageId, defaultLanguageId),
        CategoryName = technology.TechnologyArea is null
            ? ""
            : LocalizedName(technology.TechnologyArea.Translations, languageId, defaultLanguageId)
    };

    private static string LocalizedName(IEnumerable<TechnologyTranslation> translations, int languageId, int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId)?.Name;
        if (!string.IsNullOrWhiteSpace(selected)) return selected;
        var defaultName = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId)?.Name;
        return defaultName ?? "";
    }

    private static string LocalizedName(IEnumerable<TechnologyAreaTranslation> translations, int languageId, int defaultLanguageId)
    {
        var rows = translations.ToList();
        var selected = rows.SingleOrDefault(x => x.SiteLanguageId == languageId)?.Name;
        if (!string.IsNullOrWhiteSpace(selected)) return selected;
        var defaultName = rows.SingleOrDefault(x => x.SiteLanguageId == defaultLanguageId)?.Name;
        return defaultName ?? "";
    }

    private static async Task<(int DefaultLanguageId, HashSet<int> LanguageIds)> GetLanguageContextAsync(
        PortfolioDbContext db,
        CancellationToken cancellationToken)
    {
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguage = languages.SingleOrDefault(x => x.IsDefault)
            ?? throw new InvalidOperationException("Configure a default site language before managing technologies.");
        return (defaultLanguage.Id, languages.Select(x => x.Id).ToHashSet());
    }

    private static Task ValidateLanguageIdsAsync(
        PortfolioDbContext db,
        IEnumerable<int> ids,
        HashSet<int> languageIds,
        CancellationToken cancellationToken)
    {
        if (ids.Any(id => !languageIds.Contains(id)))
            throw new InvalidOperationException("A translation references a language that does not exist.");
        return Task.CompletedTask;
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

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string Limit(string? value, int maxLength)
    {
        var text = value ?? "";
        if (text.Length > maxLength) throw new InvalidOperationException($"Text can contain up to {maxLength:N0} characters.");
        return text;
    }
}
