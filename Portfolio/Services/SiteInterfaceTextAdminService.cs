using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class SiteInterfaceTextAdminService(
    IDbContextFactory<PortfolioDbContext> contextFactory) : ISiteInterfaceTextAdminService
{
    public async Task<IReadOnlyList<SiteInterfaceTextEdit>> GetTranslationsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking()
            .OrderBy(language => language.DisplayOrder)
            .ThenBy(language => language.Name)
            .ToListAsync(cancellationToken);
        var storedValues = await db.SiteInterfaceTextTranslations.AsNoTracking()
            .ToDictionaryAsync(
                translation => (translation.Key, translation.SiteLanguageId),
                translation => translation.Value,
                cancellationToken);

        return SiteInterfaceTextCatalog.Definitions.Select(definition => new SiteInterfaceTextEdit
        {
            Key = definition.Key,
            Group = definition.Group,
            Label = definition.Label,
            Multiline = definition.Multiline,
            MaxLength = definition.MaxLength,
            Values = languages.ToDictionary(
                language => language.Id,
                language => storedValues.GetValueOrDefault((definition.Key, language.Id)))
        }).ToList();
    }

    public async Task SaveTranslationsAsync(
        IReadOnlyCollection<SiteInterfaceTextEdit> translations,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(translations);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguageId = languages.SingleOrDefault(language => language.IsDefault)?.Id
            ?? throw new InvalidOperationException("Configure a default site language before saving text.");
        var validLanguageIds = languages.Select(language => language.Id).ToHashSet();
        var definitions = SiteInterfaceTextCatalog.Definitions.ToDictionary(definition => definition.Key);
        var supplied = translations.ToDictionary(item => item.Key);

        if (supplied.Count != definitions.Count || supplied.Keys.Any(key => !definitions.ContainsKey(key)))
            throw new InvalidOperationException("The text list is incomplete or contains unknown entries.");

        foreach (var definition in SiteInterfaceTextCatalog.Definitions)
        {
            var input = supplied[definition.Key];
            if (input.Values.Keys.Any(languageId => !validLanguageIds.Contains(languageId)))
                throw new InvalidOperationException("A text translation references a language that does not exist.");
            if (string.IsNullOrWhiteSpace(input.Values.GetValueOrDefault(defaultLanguageId)))
                throw new InvalidOperationException($"Enter the default-language translation for “{definition.Label}”.");
            if (input.Values.Values.Any(value => value?.Length > definition.MaxLength))
                throw new InvalidOperationException($"“{definition.Label}” exceeds its {definition.MaxLength:N0}-character limit.");
        }

        var stored = await db.SiteInterfaceTextTranslations.ToListAsync(cancellationToken);
        foreach (var definition in SiteInterfaceTextCatalog.Definitions)
        {
            var input = supplied[definition.Key];
            foreach (var (languageId, value) in input.Values)
            {
                var translation = stored.SingleOrDefault(item =>
                    item.Key == definition.Key && item.SiteLanguageId == languageId);
                if (translation is null)
                {
                    translation = new SiteInterfaceTextTranslation
                    {
                        Key = definition.Key,
                        SiteLanguageId = languageId
                    };
                    db.SiteInterfaceTextTranslations.Add(translation);
                    stored.Add(translation);
                }

                translation.Value = value?.Trim() ?? "";
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
