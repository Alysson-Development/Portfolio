using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class AboutAdminService(
    IDbContextFactory<PortfolioDbContext> contextFactory,
    IAssetService assets,
    ILogger<AboutAdminService> logger) : IAboutAdminService
{
    private static readonly string[] ProficiencyLevels = ["Basic", "Intermediate", "Advanced"];

    public async Task<AboutEdit> GetAboutAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().OrderBy(x => x.DisplayOrder).ToListAsync(cancellationToken);
        var settings = await db.AboutSettings.AsNoTracking()
            .Include(x => x.ProfileAsset)
            .SingleOrDefaultAsync(cancellationToken);
        var blocks = await db.AboutContentBlocks.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        var summaryBlock = blocks.FirstOrDefault();
        var summaryTitleTranslations = languages.ToDictionary(
            language => language.Id,
            language => (string?)summaryBlock?.Translations.SingleOrDefault(x => x.SiteLanguageId == language.Id)?.Title);
        var summaryTranslations = languages.ToDictionary(
            language => language.Id,
            language =>
            {
                var translation = summaryBlock?.Translations.SingleOrDefault(x => x.SiteLanguageId == language.Id);
                return (string?)translation?.Content;
            });

        return new AboutEdit
        {
            Id = settings?.Id ?? 0,
            SummaryBlockId = summaryBlock?.Id ?? 0,
            ProfileAssetId = settings?.ProfileAssetId,
            ProfileImageUrl = settings?.ProfileAsset?.BlobUrl,
            SummaryTitleTranslations = summaryTitleTranslations,
            SummaryTranslations = summaryTranslations,
            ContentBlocks = blocks.Skip(1).Select(block => new AboutContentBlockEdit
            {
                Id = block.Id,
                DisplayOrder = block.DisplayOrder - 1,
                Translations = block.Translations.ToDictionary(
                    x => x.SiteLanguageId,
                    x => new AboutContentBlockTranslationEdit { Title = x.Title, Content = x.Content })
            }).ToList()
        };
    }

    public async Task<IReadOnlyList<string>> SaveAboutAsync(AboutEdit input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        if (!languages.Any(x => x.IsDefault))
            throw new InvalidOperationException("Configure a default site language before editing the About section.");
        ValidateLanguageIds(input.SummaryTitleTranslations.Keys, languages);
        ValidateLanguageIds(input.SummaryTranslations.Keys, languages);
        ValidateContentBlocks(input.ContentBlocks, languages);
        await ValidateAssetAsync(db, input.ProfileAssetId, AssetKind.Image, cancellationToken);

        var settings = await db.AboutSettings.SingleOrDefaultAsync(cancellationToken);
        var oldProfileAssetId = settings?.ProfileAssetId;
        var blocks = await db.AboutContentBlocks.Include(x => x.Translations).ToListAsync(cancellationToken);
        var summaryBlock = input.SummaryBlockId == 0
            ? null
            : blocks.SingleOrDefault(x => x.Id == input.SummaryBlockId)
                ?? throw new InvalidOperationException("The introduction block was not found.");

        var detailIds = input.ContentBlocks.Where(x => x.Id > 0).Select(x => x.Id).ToArray();
        if (detailIds.Distinct().Count() != detailIds.Length
            || detailIds.Any(id => blocks.All(x => x.Id != id) || id == input.SummaryBlockId))
            throw new InvalidOperationException("The description contains an invalid or duplicate block.");

        if (settings is null)
        {
            settings = new AboutSettings();
            db.AboutSettings.Add(settings);
        }

        var profileAsset = input.ProfileAssetId is int profileId
            ? await db.Assets.SingleAsync(x => x.Id == profileId, cancellationToken)
            : null;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        settings.ProfileAssetId = profileAsset?.Id;
        settings.ProfileAsset = profileAsset;

        summaryBlock ??= new AboutContentBlock();
        summaryBlock.DisplayOrder = 0;
        if (summaryBlock.Id == 0) db.AboutContentBlocks.Add(summaryBlock);
        foreach (var (languageId, content) in input.SummaryTranslations)
        {
            var translation = summaryBlock.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (translation is null)
            {
                translation = new AboutContentBlockTranslation { SiteLanguageId = languageId };
                summaryBlock.Translations.Add(translation);
            }
            translation.Title = Limit(Clean(input.SummaryTitleTranslations.GetValueOrDefault(languageId)), 300);
            translation.Content = Limit(content, 100_000);
        }

        foreach (var block in blocks.Where(x => x.Id > 0 && x.Id != summaryBlock.Id && !detailIds.Contains(x.Id)).ToList())
            db.AboutContentBlocks.Remove(block);

        var existingDetails = blocks.Where(x => x.Id != summaryBlock.Id).ToDictionary(x => x.Id);
        var orderedDrafts = input.ContentBlocks.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToList();
        for (var index = 0; index < orderedDrafts.Count; index++)
        {
            var draft = orderedDrafts[index];
            if (draft.DisplayOrder < 0)
                throw new InvalidOperationException("Block order cannot be negative.");
            var block = draft.Id > 0
                ? existingDetails[draft.Id]
                : new AboutContentBlock();
            block.DisplayOrder = index + 1;
            if (draft.Id == 0) db.AboutContentBlocks.Add(block);

            foreach (var (languageId, value) in draft.Translations)
            {
                var translation = block.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
                if (translation is null)
                {
                    translation = new AboutContentBlockTranslation { SiteLanguageId = languageId };
                    block.Translations.Add(translation);
                }
                translation.Title = Limit(Clean(value.Title), 300);
                translation.Content = Limit(value.Content, 100_000);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        input.Id = settings.Id;
        input.SummaryBlockId = summaryBlock.Id;

        return oldProfileAssetId is int oldId && oldId != settings.ProfileAssetId
            ? await CleanupAssetAsync(oldId, cancellationToken)
            : [];
    }

    public async Task<IReadOnlyList<SoftSkillEdit>> GetSoftSkillsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var skills = await db.SoftSkills.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
        return skills.Select(x => new SoftSkillEdit
        {
            Id = x.Id,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive,
            Translations = x.Translations.ToDictionary(
                t => t.SiteLanguageId,
                t => new LocalizedTextEdit { Name = t.Name, Description = t.Description })
        }).ToList();
    }

    public async Task SaveSoftSkillAsync(SoftSkillEdit input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.DisplayOrder < 0)
            throw new InvalidOperationException("Display order cannot be negative.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguageId = GetDefaultLanguageId(languages);
        ValidateLanguageIds(input.Translations.Keys, languages);
        if (string.IsNullOrWhiteSpace(input.Translations.GetValueOrDefault(defaultLanguageId)?.Name))
            throw new InvalidOperationException("Enter the skill name in the default language.");

        var entity = input.Id == 0
            ? new SoftSkill()
            : await db.SoftSkills.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == input.Id, cancellationToken)
                ?? throw new InvalidOperationException("The skill was not found.");
        entity.DisplayOrder = input.DisplayOrder;
        entity.IsActive = input.IsActive;
        if (input.Id == 0) db.SoftSkills.Add(entity);

        foreach (var (languageId, value) in input.Translations)
        {
            var translation = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (translation is null)
            {
                translation = new SoftSkillTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(translation);
            }
            translation.Name = Limit(value.Name.Trim(), 200);
            translation.Description = Limit(Clean(value.Description), 2000);
        }

        await db.SaveChangesAsync(cancellationToken);
        input.Id = entity.Id;
    }

    public async Task ReorderSoftSkillsAsync(IReadOnlyList<int> orderedSkillIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var skills = await db.SoftSkills.ToListAsync(cancellationToken);
        if (orderedSkillIds.Count != skills.Count || orderedSkillIds.Distinct().Count() != skills.Count
            || orderedSkillIds.Any(id => skills.All(skill => skill.Id != id)))
            throw new InvalidOperationException("The soft skill order is invalid.");

        var byId = skills.ToDictionary(skill => skill.Id);
        for (var index = 0; index < orderedSkillIds.Count; index++)
            byId[orderedSkillIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteSoftSkillAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entity = await db.SoftSkills.SingleOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("The skill was not found.");
        db.SoftSkills.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PersonalLanguageEdit>> GetPersonalLanguagesAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.Languages.AsNoTracking()
            .Include(x => x.Translations)
            .Include(x => x.CertificateAsset)
            .Where(x => x.Translations.Any())
            .OrderBy(x => x.Order).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return languages.Select(language =>
        {
            var translations = language.Translations.ToDictionary(
                x => x.SiteLanguageId,
                x => new PersonalLanguageTranslationEdit { Name = x.Name, GeneralLevel = x.GeneralLevel });
            return new PersonalLanguageEdit
            {
                Id = language.Id,
                IsNative = language.IsNative,
                GeneralLevel = NormalizeLevelOrDefault(language.GeneralLevel),
                Listening = NormalizeLevelOrDefault(language.Listening),
                Reading = NormalizeLevelOrDefault(language.Reading),
                Writing = NormalizeLevelOrDefault(language.Writing),
                Speaking = NormalizeLevelOrDefault(language.Speaking),
                CertificateAssetId = language.CertificateAssetId,
                CertificateUrl = language.CertificateAsset?.BlobUrl,
                DisplayOrder = language.Order,
                Translations = translations
            };
        }).ToList();
    }

    public async Task<IReadOnlyList<string>> SavePersonalLanguageAsync(
        PersonalLanguageEdit input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.DisplayOrder < 0)
            throw new InvalidOperationException("Display order cannot be negative.");

        var generalLevel = NormalizeLevel(input.GeneralLevel, "geral");
        var listening = NormalizeLevel(input.Listening, "Listening");
        var reading = NormalizeLevel(input.Reading, "Reading");
        var writing = NormalizeLevel(input.Writing, "Writing");
        var speaking = NormalizeLevel(input.Speaking, "Speaking");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var siteLanguages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguageId = GetDefaultLanguageId(siteLanguages);
        ValidateLanguageIds(input.Translations.Keys, siteLanguages);
        var defaultTranslation = input.Translations.GetValueOrDefault(defaultLanguageId);
        if (string.IsNullOrWhiteSpace(defaultTranslation?.Name))
            throw new InvalidOperationException("Enter the personal language name in the default site language.");
        await ValidateAssetAsync(db, input.CertificateAssetId, AssetKind.Document, cancellationToken);

        var entity = input.Id == 0
            ? new Language()
            : await db.Languages.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == input.Id, cancellationToken)
                ?? throw new InvalidOperationException("The personal language was not found.");
        var oldCertificateAssetId = entity.CertificateAssetId;
        var certificate = input.CertificateAssetId is int certificateId
            ? await db.Assets.SingleAsync(x => x.Id == certificateId, cancellationToken)
            : null;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        entity.GeneralLevel = generalLevel;
        entity.IsNative = input.IsNative;
        entity.Listening = listening;
        entity.Reading = reading;
        entity.Writing = writing;
        entity.Speaking = speaking;
        entity.CertificateAssetId = certificate?.Id;
        entity.CertificateAsset = certificate;
        entity.Order = input.DisplayOrder;
        if (input.Id == 0) db.Languages.Add(entity);

        foreach (var (languageId, value) in input.Translations)
        {
            var translation = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (translation is null)
            {
                translation = new LanguageTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(translation);
            }
            translation.Name = Limit(value.Name?.Trim(), 100);
            translation.GeneralLevel = generalLevel;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        input.Id = entity.Id;

        return oldCertificateAssetId is int oldId && oldId != entity.CertificateAssetId
            ? await CleanupAssetAsync(oldId, cancellationToken)
            : [];
    }

    public async Task ReorderPersonalLanguagesAsync(IReadOnlyList<int> orderedLanguageIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.Languages
            .Where(language => language.Translations.Any())
            .ToListAsync(cancellationToken);
        if (orderedLanguageIds.Count != languages.Count || orderedLanguageIds.Distinct().Count() != languages.Count
            || orderedLanguageIds.Any(id => languages.All(language => language.Id != id)))
            throw new InvalidOperationException("The personal language order is invalid.");

        var byId = languages.ToDictionary(language => language.Id);
        for (var index = 0; index < orderedLanguageIds.Count; index++)
            byId[orderedLanguageIds[index]].Order = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> DeletePersonalLanguageAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entity = await db.Languages.SingleOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("The personal language was not found.");
        var certificateAssetId = entity.CertificateAssetId;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.Languages.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return certificateAssetId is int assetId
            ? await CleanupAssetAsync(assetId, cancellationToken)
            : [];
    }

    private async Task<IReadOnlyList<string>> CleanupAssetAsync(int assetId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await assets.RequestDeletionAsync(assetId, cancellationToken);
            return result.RetryScheduled
                ? ["The change was saved, but one file is still pending deletion."]
                : [];
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "About data was persisted, but cleanup for asset {AssetId} failed.", assetId);
            return ["The change was saved, but a file could not be cleaned up."];
        }
    }

    private static async Task ValidateAssetAsync(
        PortfolioDbContext db,
        int? assetId,
        AssetKind expectedKind,
        CancellationToken cancellationToken)
    {
        if (assetId is not int id) return;
        var asset = await db.Assets.SingleOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("The selected file was not found.");
        if (asset.Kind != expectedKind || asset.DeletionStatus != AssetDeletionStatus.Active)
            throw new InvalidOperationException("The selected file is inactive or has an incompatible format.");
    }

    private static void ValidateContentBlocks(IEnumerable<AboutContentBlockEdit> blocks, IReadOnlyCollection<SiteLanguage> languages)
    {
        foreach (var block in blocks)
        {
            if (block.DisplayOrder < 0)
                throw new InvalidOperationException("Block order cannot be negative.");
            ValidateLanguageIds(block.Translations.Keys, languages);
            foreach (var translation in block.Translations.Values)
            {
                if (translation.Content.Length > 100_000)
                    throw new InvalidOperationException("Each block can contain up to 100,000 characters.");
            }
        }
    }

    private static void ValidateLanguageIds(IEnumerable<int> ids, IReadOnlyCollection<SiteLanguage> languages)
    {
        var validIds = languages.Select(x => x.Id).ToHashSet();
        if (ids.Any(id => !validIds.Contains(id)))
            throw new InvalidOperationException("A translation references a language that does not exist.");
    }

    private static int GetDefaultLanguageId(IReadOnlyCollection<SiteLanguage> languages)
        => languages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? throw new InvalidOperationException("Configure a default site language before saving.");

    private static string NormalizeLevel(string? value, string label)
    {
        var level = ProficiencyLevels.SingleOrDefault(x => string.Equals(x, value?.Trim(), StringComparison.OrdinalIgnoreCase));
        return level ?? throw new InvalidOperationException($"Select a valid level for {label}.");
    }

    private static string NormalizeLevelOrDefault(string? value)
        => ProficiencyLevels.SingleOrDefault(x => string.Equals(x, value?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? "Basic";

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string Limit(string? value, int maxLength)
    {
        var text = value ?? "";
        if (text.Length > maxLength)
            throw new InvalidOperationException($"Text can contain up to {maxLength:N0} characters.");
        return text;
    }
}
