using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class ContactAdminService(
    IDbContextFactory<PortfolioDbContext> contextFactory) : IContactAdminService
{
    public async Task<IReadOnlyList<ContactLinkListItem>> GetContactLinksAsync(
        int? siteLanguageId = null,
        CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguageId = languages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? throw new InvalidOperationException("Configure a default site language before managing contact links.");
        var languageId = siteLanguageId is int selected && languages.Any(x => x.Id == selected)
            ? selected
            : defaultLanguageId;
        var contacts = await db.ContactLinks.AsNoTracking()
            .Include(x => x.Translations)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return contacts.Select(contact =>
        {
            var translations = contact.Translations.ToDictionary(x => x.SiteLanguageId, x => (string?)x.Name);
            return new ContactLinkListItem
            {
                Id = contact.Id,
                Name = SelectName(translations, languageId, defaultLanguageId),
                IconUrl = PublicProjectUrls.NormalizeResourceUrl(contact.Icon),
                Url = contact.Url,
                DisplayOrder = contact.DisplayOrder,
                IsVisible = contact.IsVisible,
                Translations = translations
            };
        }).ToList();
    }

    public async Task SaveContactLinkAsync(ContactLinkEdit contact, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(contact);
        if (contact.DisplayOrder < 0)
            throw new InvalidOperationException("Display order cannot be negative.");
        var normalizedUrl = ContactDestinationValidator.Normalize(contact.Url);
        var iconUrl = ContactDestinationValidator.TryGetEmail(normalizedUrl, out _)
            ? null
            : PublicProjectUrls.NormalizeResourceUrl(contact.IconUrl)
                ?? throw new InvalidOperationException("Upload an icon image for this contact link.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.AsNoTracking().ToListAsync(cancellationToken);
        var defaultLanguageId = languages.SingleOrDefault(x => x.IsDefault)?.Id
            ?? throw new InvalidOperationException("Configure a default site language before saving contact links.");
        var languageIds = languages.Select(x => x.Id).ToHashSet();
        if (contact.Translations.Keys.Any(id => !languageIds.Contains(id)))
            throw new InvalidOperationException("A translation references a language that does not exist.");

        var defaultName = Clean(contact.Translations.GetValueOrDefault(defaultLanguageId));
        if (defaultName is null)
            throw new InvalidOperationException("Enter the label in the default site language.");

        var entity = contact.Id == 0
            ? new ContactLink()
            : await db.ContactLinks.Include(x => x.Translations)
                .SingleOrDefaultAsync(x => x.Id == contact.Id, cancellationToken)
                ?? throw new InvalidOperationException("The contact link was not found.");

        entity.Icon = iconUrl ?? "";
        entity.Url = normalizedUrl;
        entity.DisplayOrder = contact.DisplayOrder;
        entity.IsVisible = contact.IsVisible;
        if (contact.Id == 0)
            db.ContactLinks.Add(entity);

        foreach (var (languageId, value) in contact.Translations)
        {
            var name = Clean(value);
            if (name?.Length > 200)
                throw new InvalidOperationException("The label can contain up to 200 characters.");

            var translation = entity.Translations.SingleOrDefault(x => x.SiteLanguageId == languageId);
            if (translation is null)
            {
                translation = new ContactLinkTranslation { SiteLanguageId = languageId };
                entity.Translations.Add(translation);
            }
            translation.Name = name ?? "";
        }

        await db.SaveChangesAsync(cancellationToken);
        contact.Id = entity.Id;
        contact.Url = normalizedUrl;
        contact.IconUrl = iconUrl;
    }

    public async Task ReorderContactLinksAsync(IReadOnlyList<int> orderedContactIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var contacts = await db.ContactLinks.ToListAsync(cancellationToken);
        if (orderedContactIds.Count != contacts.Count || orderedContactIds.Distinct().Count() != contacts.Count
            || orderedContactIds.Any(id => contacts.All(contact => contact.Id != id)))
            throw new InvalidOperationException("The contact link order is invalid.");

        var byId = contacts.ToDictionary(contact => contact.Id);
        for (var index = 0; index < orderedContactIds.Count; index++)
            byId[orderedContactIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteContactLinkAsync(int contactLinkId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entity = await db.ContactLinks.SingleOrDefaultAsync(x => x.Id == contactLinkId, cancellationToken)
            ?? throw new InvalidOperationException("The contact link was not found.");
        db.ContactLinks.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string SelectName(
        IReadOnlyDictionary<int, string?> translations,
        int languageId,
        int defaultLanguageId)
    {
        if (translations.TryGetValue(languageId, out var selected) && !string.IsNullOrWhiteSpace(selected))
            return selected;
        if (translations.TryGetValue(defaultLanguageId, out var fallback) && !string.IsNullOrWhiteSpace(fallback))
            return fallback;
        return translations.Values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? "";
    }

    private static string? Clean(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }
}
