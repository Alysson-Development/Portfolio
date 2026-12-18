using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class GeneralAdminService(
    IDbContextFactory<PortfolioDbContext> factory,
    IAssetService assets) : IGeneralAdminService
{
    private static readonly Regex HexColor = new("^#[0-9a-fA-F]{6}$", RegexOptions.CultureInvariant);
    private static readonly Regex FontFamily = new("^[a-zA-Z0-9 _-]{1,80}$", RegexOptions.CultureInvariant);

    public async Task<GeneralSettingsEdit> GetSettingsAsync(int languageId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var settings = await db.SiteSettings
            .Include(x => x.Translations)
            .Include(x => x.LogoAsset)
            .Include(x => x.ProfileImageAsset)
            .Include(x => x.ResumeAsset)
            .SingleOrDefaultAsync(cancellationToken);

        if (settings is null)
            return new GeneralSettingsEdit();

        var translation = settings.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
        return ToEdit(settings, translation);
    }

    public async Task<IReadOnlyList<GeneralSettingsEdit>> GetSettingsTranslationsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var settings = await db.SiteSettings
            .AsNoTracking()
            .Include(x => x.Translations)
            .Include(x => x.LogoAsset)
            .Include(x => x.ProfileImageAsset)
            .Include(x => x.ResumeAsset)
            .SingleOrDefaultAsync(cancellationToken);

        return settings?.Translations.Select(x => ToEdit(settings, x)).ToList() ?? [];
    }

    public async Task SaveSettingsAsync(GeneralSettingsEdit input, int languageId, CancellationToken cancellationToken = default)
    {
        var storedTranslations = await GetSettingsTranslationsAsync(cancellationToken);
        var translations = storedTranslations.ToDictionary(x => x.SiteLanguageId);
        translations[languageId] = input;

        var defaultLanguage = await GetDefaultLanguageIdAsync(cancellationToken);
        if (defaultLanguage is int defaultId && !translations.ContainsKey(defaultId))
            translations[defaultId] = await GetSettingsAsync(defaultId, cancellationToken);

        await SaveSettingsTranslationsAsync(input, translations, cancellationToken);
    }

    public async Task SaveSettingsTranslationsAsync(
        GeneralSettingsEdit input,
        IReadOnlyDictionary<int, GeneralSettingsEdit> translations,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(translations);

        if (!new EmailAddressAttribute().IsValid(input.Email))
            throw new InvalidOperationException("Enter a valid email address.");

        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        if (languages.Count == 0)
            throw new InvalidOperationException("Add a site language before editing settings.");
        if (translations.Keys.Except(languages.Select(x => x.Id)).Any())
            throw new InvalidOperationException("A translation references a language that does not exist.");

        foreach (var translation in translations.Values)
        {
            if (!string.IsNullOrWhiteSpace(translation.SiteName) && translation.SiteName.Length > 160)
                throw new InvalidOperationException("The site name can contain up to 160 characters.");
            ValidateMaxLength(translation.DisplayName, 160, "Display name");
            ValidateMaxLength(translation.ProfessionalTitle, 240, "Professional title");
            ValidateMaxLength(translation.HeroTitle, 240, "Hero title");
            ValidateMaxLength(translation.HeroDescription, 2000, "Hero description");
            ValidateMaxLength(translation.SeoTitle, 240, "SEO title");
            ValidateMaxLength(translation.SeoDescription, 1000, "SEO description");
        }

        var defaultLanguage = languages.SingleOrDefault(x => x.IsDefault)
            ?? throw new InvalidOperationException("Configure a default site language before saving.");
        if (!translations.TryGetValue(defaultLanguage.Id, out var defaultTranslation)
            || string.IsNullOrWhiteSpace(defaultTranslation.SiteName))
            throw new InvalidOperationException("The site name is required in the default language.");

        await ValidateAssetAsync(db, input.LogoAssetId, AssetKind.Image, cancellationToken);
        await ValidateAssetAsync(db, input.ProfileImageAssetId, AssetKind.Image, cancellationToken);
        await ValidateAssetAsync(db, input.ResumeAssetId, AssetKind.Document, cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var settings = input.Id == 0
            ? new SiteSettings()
            : await db.SiteSettings.Include(x => x.Translations)
                .SingleAsync(x => x.Id == input.Id, cancellationToken);
        var oldAssetIds = new[]
        {
            settings.LogoAssetId,
            settings.ProfileImageAssetId,
            settings.ResumeAssetId
        };

        settings.Email = input.Email.Trim();
        settings.LogoAssetId = input.LogoAssetId;
        settings.ProfileImageAssetId = input.ProfileImageAssetId;
        settings.ResumeAssetId = input.ResumeAssetId;

        if (input.Id == 0)
            db.SiteSettings.Add(settings);

        foreach (var (languageId, value) in translations)
        {
            var translation = settings.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (translation is null)
            {
                translation = new SiteSettingsTranslation { SiteLanguageId = languageId };
                settings.Translations.Add(translation);
            }

            translation.SiteName = value.SiteName?.Trim() ?? "";
            translation.DisplayName = Trim(value.DisplayName);
            translation.ProfessionalTitle = Trim(value.ProfessionalTitle);
            translation.HeroTitle = Trim(value.HeroTitle);
            translation.HeroDescription = Trim(value.HeroDescription);
            translation.SeoTitle = Trim(value.SeoTitle);
            translation.SeoDescription = Trim(value.SeoDescription);
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var newAssetIds = new HashSet<int>(
            new[] { settings.LogoAssetId, settings.ProfileImageAssetId, settings.ResumeAssetId }
                .Where(x => x.HasValue)
                .Select(x => x!.Value));
        foreach (var oldAssetId in oldAssetIds.Where(x => x.HasValue).Select(x => x!.Value).Distinct())
        {
            if (!newAssetIds.Contains(oldAssetId))
                await assets.RequestDeletionAsync(oldAssetId, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<SiteSection>> GetSectionsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.SiteSections
            .AsNoTracking()
            .Where(x => SiteSectionCatalog.Keys.Contains(x.Key))
            .Include(x => x.Translations)
            .ThenInclude(x => x.SiteLanguage)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<SectionEdit> GetSectionAsync(int id, int languageId, CancellationToken cancellationToken = default)
    {
        var translations = await GetSectionTranslationsAsync(id, cancellationToken);
        return translations.SingleOrDefault(x => x.SiteLanguageId == languageId)
            ?? await GetSectionFallbackAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<SectionEdit>> GetSectionTranslationsAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var section = await db.SiteSections
            .AsNoTracking()
            .Include(x => x.Translations)
            .SingleOrDefaultAsync(
                x => x.Id == id && SiteSectionCatalog.Keys.Contains(x.Key),
                cancellationToken)
            ?? throw new InvalidOperationException("The structural section was not found.");

        return section.Translations.Select(x => ToEdit(section, x)).ToList();
    }

    public async Task SaveSectionAsync(SectionEdit input, int languageId, CancellationToken cancellationToken = default)
    {
        var storedTranslations = await GetSectionTranslationsAsync(input.Id, cancellationToken);
        var translations = storedTranslations.ToDictionary(x => x.SiteLanguageId);
        translations[languageId] = input;

        var defaultLanguage = await GetDefaultLanguageIdAsync(cancellationToken);
        if (defaultLanguage is int defaultId && !translations.ContainsKey(defaultId))
            translations[defaultId] = await GetSectionFallbackAsync(input.Id, cancellationToken);

        await SaveSectionTranslationsAsync(input, translations, cancellationToken);
    }

    public async Task SaveSectionTranslationsAsync(
        SectionEdit input,
        IReadOnlyDictionary<int, SectionEdit> translations,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(translations);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var section = await db.SiteSections
            .Include(x => x.Translations)
            .SingleOrDefaultAsync(
                x => x.Id == input.Id && SiteSectionCatalog.Keys.Contains(x.Key),
                cancellationToken)
            ?? throw new InvalidOperationException("The structural section was not found.");
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        if (translations.Keys.Except(languages.Select(x => x.Id)).Any())
            throw new InvalidOperationException("A translation references a language that does not exist.");

        var defaultLanguageId = languages.SingleOrDefault(x => x.IsDefault)?.Id;
        var defaultTranslation = defaultLanguageId is int id && translations.TryGetValue(id, out var defaultValue)
            ? defaultValue
            : null;
        if (string.IsNullOrWhiteSpace(defaultTranslation?.Title))
            throw new InvalidOperationException("The section title is required in the default language.");
        if (section.Key == "hero" && string.IsNullOrWhiteSpace(defaultTranslation?.ResumeButtonLabel))
            throw new InvalidOperationException("The CV download button text is required in the default language.");

        section.IsVisible = input.IsVisible;
        section.ShowInNavigation = input.ShowInNavigation;
        section.DisplayOrder = input.DisplayOrder;
        foreach (var (languageId, value) in translations)
        {
            ValidateMaxLength(value.Title, 160, "Title");
            ValidateMaxLength(value.Description, 2000, "Description");
            ValidateMaxLength(value.NavigationLabel, 80, "Nome da Navbar");
            ValidateMaxLength(value.ResumeButtonLabel, 120, "CV download button text");
            var translation = section.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (translation is null)
            {
                translation = new SiteSectionTranslation { SiteLanguageId = languageId };
                section.Translations.Add(translation);
            }

            translation.Title = value.Title?.Trim() ?? "";
            translation.Description = Trim(value.Description);
            translation.NavigationLabel = Trim(value.NavigationLabel);
            translation.ResumeButtonLabel = Trim(value.ResumeButtonLabel);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ReorderSectionsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var sections = await db.SiteSections
            .Where(x => SiteSectionCatalog.Keys.Contains(x.Key))
            .ToListAsync(cancellationToken);
        if (sections.Count != ids.Count
            || sections.Count != SiteSectionCatalog.Sections.Count
            || ids.Distinct().Count() != ids.Count
            || ids.Except(sections.Select(x => x.Id)).Any())
            throw new InvalidOperationException("The order must include all six structural sections.");

        foreach (var (id, index) in ids.Select((id, index) => (Id: id, Index: index)))
            sections.Single(x => x.Id == id).DisplayOrder = index + 1;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<ThemeSettings> GetThemeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.ThemeSettings.SingleOrDefaultAsync(cancellationToken) ?? Defaults();
    }

    public async Task SaveThemeAsync(ThemeSettings theme, CancellationToken cancellationToken = default)
    {
        if (!HexColor.IsMatch(theme.PrimaryColor1)
            || !HexColor.IsMatch(theme.PrimaryColor2)
            || !HexColor.IsMatch(theme.PrimaryColor3))
            throw new InvalidOperationException("Each of the three colors must use the #RRGGBB hexadecimal format.");

        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var entity = await db.ThemeSettings.SingleOrDefaultAsync(cancellationToken);
        if (entity is null)
        {
            entity = Defaults();
            db.ThemeSettings.Add(entity);
        }

        entity.PrimaryColor1 = theme.PrimaryColor1.ToUpperInvariant();
        entity.PrimaryColor2 = theme.PrimaryColor2.ToUpperInvariant();
        entity.PrimaryColor3 = theme.PrimaryColor3.ToUpperInvariant();
        entity.FixedBlack = "#44210D";
        entity.FixedWhite = "#FFDCB5";
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task ResetThemeAsync(CancellationToken cancellationToken = default)
        => SaveThemeAsync(Defaults(), cancellationToken);

    public async Task<FontSettings> GetFontsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.FontSettings
            .Include(x => x.HeadingFontAsset)
            .Include(x => x.DescriptionFontAsset)
            .SingleOrDefaultAsync(cancellationToken) ?? new FontSettings();
    }

    public async Task SaveFontsAsync(FontSettings fonts, CancellationToken cancellationToken = default)
    {
        ValidateMaxLength(fonts.HeadingFontFamily, 80, "Heading font family");
        ValidateMaxLength(fonts.DescriptionFontFamily, 80, "Body font family");
        if (fonts.HeadingFontAssetId.HasValue && string.IsNullOrWhiteSpace(fonts.HeadingFontFamily)
            || fonts.DescriptionFontAssetId.HasValue && string.IsNullOrWhiteSpace(fonts.DescriptionFontFamily))
            throw new InvalidOperationException("Enter a font family name for each uploaded font.");
        if (!string.IsNullOrWhiteSpace(fonts.HeadingFontFamily) && !FontFamily.IsMatch(fonts.HeadingFontFamily)
            || !string.IsNullOrWhiteSpace(fonts.DescriptionFontFamily) && !FontFamily.IsMatch(fonts.DescriptionFontFamily))
            throw new InvalidOperationException("Font family names may contain only letters, numbers, spaces, hyphens, and underscores.");

        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await ValidateAssetAsync(db, fonts.HeadingFontAssetId, AssetKind.Font, cancellationToken);
        await ValidateAssetAsync(db, fonts.DescriptionFontAssetId, AssetKind.Font, cancellationToken);
        var entity = await db.FontSettings.SingleOrDefaultAsync(cancellationToken);
        var oldAssetIds = new[] { entity?.HeadingFontAssetId, entity?.DescriptionFontAssetId };
        if (entity is null)
        {
            entity = new FontSettings();
            db.FontSettings.Add(entity);
        }

        entity.HeadingFontAssetId = fonts.HeadingFontAssetId;
        entity.DescriptionFontAssetId = fonts.DescriptionFontAssetId;
        entity.HeadingFontFamily = Trim(fonts.HeadingFontFamily);
        entity.DescriptionFontFamily = Trim(fonts.DescriptionFontFamily);
        await db.SaveChangesAsync(cancellationToken);

        var newAssetIds = new HashSet<int>(
            new[] { entity.HeadingFontAssetId, entity.DescriptionFontAssetId }
                .Where(x => x.HasValue)
                .Select(x => x!.Value));
        foreach (var oldAssetId in oldAssetIds.Where(x => x.HasValue).Select(x => x!.Value).Distinct())
        {
            if (!newAssetIds.Contains(oldAssetId))
                await assets.RequestDeletionAsync(oldAssetId, cancellationToken);
        }
    }

    public async Task<int> CountMissingSettingsTranslationsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        if (!await db.SiteSettings.AnyAsync(cancellationToken))
            return 0;

        var languages = await db.SiteLanguages
            .Where(x => x.IsEnabled)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        if (languages.Count == 0)
            return 0;

        var translations = await db.SiteSettingsTranslations
            .Where(x => languages.Contains(x.SiteLanguageId))
            .ToListAsync(cancellationToken);
        return languages.Count(languageId =>
        {
            var translation = translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            return translation is null
                || string.IsNullOrWhiteSpace(translation.SiteName)
                || string.IsNullOrWhiteSpace(translation.DisplayName)
                || string.IsNullOrWhiteSpace(translation.ProfessionalTitle)
                || string.IsNullOrWhiteSpace(translation.HeroTitle);
        });
    }

    private async Task<SectionEdit> GetSectionFallbackAsync(int id, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var section = await db.SiteSections.AsNoTracking().SingleAsync(
            x => x.Id == id && SiteSectionCatalog.Keys.Contains(x.Key),
            cancellationToken);
        return ToEdit(section, null);
    }

    private async Task<int?> GetDefaultLanguageIdAsync(CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.SiteLanguages
            .Where(x => x.IsDefault)
            .Select(x => (int?)x.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static GeneralSettingsEdit ToEdit(SiteSettings settings, SiteSettingsTranslation? translation)
        => new()
        {
            Id = settings.Id,
            SiteLanguageId = translation?.SiteLanguageId ?? 0,
            Email = settings.Email,
            LogoAssetId = settings.LogoAssetId,
            ProfileImageAssetId = settings.ProfileImageAssetId,
            ResumeAssetId = settings.ResumeAssetId,
            LogoUrl = settings.LogoAsset?.BlobUrl,
            ProfileImageUrl = settings.ProfileImageAsset?.BlobUrl,
            ResumeUrl = settings.ResumeAsset?.BlobUrl,
            SiteName = translation?.SiteName ?? "",
            DisplayName = translation?.DisplayName,
            ProfessionalTitle = translation?.ProfessionalTitle,
            HeroTitle = translation?.HeroTitle,
            HeroDescription = translation?.HeroDescription,
            SeoTitle = translation?.SeoTitle,
            SeoDescription = translation?.SeoDescription
        };

    private static SectionEdit ToEdit(SiteSection section, SiteSectionTranslation? translation)
        => new()
        {
            Id = section.Id,
            Key = section.Key,
            Route = section.Route,
            DisplayOrder = section.DisplayOrder,
            IsVisible = section.IsVisible,
            ShowInNavigation = section.ShowInNavigation,
            IsProtected = section.IsProtected,
            SiteLanguageId = translation?.SiteLanguageId ?? 0,
            Title = translation?.Title ?? section.Key,
            Description = translation?.Description,
            NavigationLabel = translation?.NavigationLabel,
            ResumeButtonLabel = translation?.ResumeButtonLabel
        };

    private static async Task ValidateAssetAsync(
        PortfolioDbContext db,
        int? assetId,
        AssetKind expectedKind,
        CancellationToken cancellationToken)
    {
        if (assetId is not int id)
            return;

        var asset = await db.Assets.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (asset is null || asset.Kind != expectedKind || asset.DeletionStatus != AssetDeletionStatus.Active)
            throw new InvalidOperationException("The selected file is not available for this field.");
        if (expectedKind == AssetKind.Font && !asset.OriginalFileName.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Fonts must use the TTF format.");
    }

    private static void ValidateMaxLength(string? value, int maximumLength, string field)
    {
        if (value?.Length > maximumLength)
            throw new InvalidOperationException($"{field} can contain up to {maximumLength} characters.");
    }

    private static string? Trim(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ThemeSettings Defaults()
        => new()
        {
            PrimaryColor1 = "#44210D",
            PrimaryColor2 = "#FFDCB5",
            PrimaryColor3 = "#C28239",
            FixedBlack = "#44210D",
            FixedWhite = "#FFDCB5"
        };
}
