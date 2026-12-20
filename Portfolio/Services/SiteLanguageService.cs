using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class SiteLanguageService(IDbContextFactory<PortfolioDbContext> contextFactory) : ISiteLanguageService
{
    private static readonly Regex LanguageCode = new("^[a-z]{2,3}(-[A-Z]{2,4})?$", RegexOptions.CultureInvariant);

    public async Task<IReadOnlyList<SiteLanguage>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.SiteLanguages.AsNoTracking().OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name).ToListAsync(cancellationToken);
    }

    public async Task<SiteLanguage?> GetDefaultAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.SiteLanguages.AsNoTracking().SingleOrDefaultAsync(x => x.IsDefault, cancellationToken);
    }

    public async Task SaveAsync(SiteLanguage language, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.Code = language.Code.Trim();
        language.Name = language.Name.Trim();
        language.NativeName = language.NativeName.Trim();
        if (!LanguageCode.IsMatch(language.Code)
            || string.IsNullOrWhiteSpace(language.Name)
            || string.IsNullOrWhiteSpace(language.NativeName)
            || language.Name.Length > 100
            || language.NativeName.Length > 100)
            throw new InvalidOperationException("The site language is invalid.");
        if (language.DisplayOrder < 0)
            throw new InvalidOperationException("Display order cannot be negative.");
        if (language.IsDefault && !language.IsEnabled)
            throw new InvalidOperationException("The default language must be enabled.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var entity = language.Id == 0 ? new SiteLanguage() : await db.SiteLanguages.SingleAsync(x => x.Id == language.Id, cancellationToken);
        var english = await db.SiteLanguages.SingleOrDefaultAsync(x => x.Code == "en", cancellationToken);
        if (english is not null
            && language.Id == english.Id
            && (!string.Equals(language.Code, "en", StringComparison.Ordinal)
                || !language.IsEnabled))
            throw new InvalidOperationException("English cannot be renamed or disabled.");
        if (!language.IsDefault
            && !await db.SiteLanguages.AnyAsync(x => x.IsDefault && x.Id != language.Id, cancellationToken)
            && !entity.IsDefault)
            throw new InvalidOperationException("The site must have a default language.");
        if (await db.SiteLanguages.AnyAsync(x => x.Id != language.Id && x.Code == language.Code, cancellationToken))
            throw new InvalidOperationException("A language with this code already exists.");
        if (language.IsDefault)
            await db.SiteLanguages.Where(x => x.Id != language.Id && x.IsDefault).ExecuteUpdateAsync(x => x.SetProperty(y => y.IsDefault, false), cancellationToken);
        else if (entity.IsDefault)
            throw new InvalidOperationException("The site must have a default language. Set another language as default before changing this one.");

        entity.Code = language.Code; entity.Name = language.Name; entity.NativeName = language.NativeName; entity.IsDefault = language.IsDefault; entity.IsEnabled = language.IsEnabled; entity.DisplayOrder = language.DisplayOrder;
        if (language.Id == 0) db.SiteLanguages.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        language.Id = entity.Id;
    }

    public async Task ReorderAsync(IReadOnlyList<int> orderedLanguageIds, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var languages = await db.SiteLanguages.ToListAsync(cancellationToken);
        if (orderedLanguageIds.Count != languages.Count || orderedLanguageIds.Distinct().Count() != languages.Count
            || orderedLanguageIds.Any(id => languages.All(language => language.Id != id)))
            throw new InvalidOperationException("The site language order is invalid.");

        var byId = languages.ToDictionary(language => language.Id);
        for (var index = 0; index < orderedLanguageIds.Count; index++)
            byId[orderedLanguageIds[index]].DisplayOrder = index;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable,
            cancellationToken);
        var entity = await db.SiteLanguages.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            await transaction.CommitAsync(cancellationToken);
            return;
        }
        if (entity.Code == "en")
            throw new InvalidOperationException("English cannot be deleted.");
        if (entity.IsDefault)
            throw new InvalidOperationException("The default language cannot be deleted. Set another language as default first.");
        if (await HasTranslationsAsync(db, id, cancellationToken))
            throw new InvalidOperationException("This language has linked translations. Disable it to preserve the content.");
        db.SiteLanguages.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task<bool> HasTranslationsAsync(PortfolioDbContext db, int id, CancellationToken cancellationToken)
        => await db.SiteSettingsTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.SiteSectionTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.SiteInterfaceTextTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.TechnologyAreaTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.TechnologyTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ProjectCategoryTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ProjectTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ProjectContentBlockTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ExperienceCategoryTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ExperienceTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ExperienceContentBlockTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.AboutContentBlockTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.SoftSkillTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.LanguageTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken)
           || await db.ContactLinkTranslations.AnyAsync(x => x.SiteLanguageId == id, cancellationToken);
}
