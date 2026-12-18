using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class PortfolioStructureInitializer(
    IDbContextFactory<PortfolioDbContext> contextFactory,
    ILogger<PortfolioStructureInitializer> logger)
{
    public const string ContentArchitectureMigrationId = "20261213200218_AddContentArchitecture";
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(612190392714)",
            cancellationToken);

        var languages = await db.SiteLanguages.ToListAsync(cancellationToken);
        var defaultLanguage = languages.SingleOrDefault(x => x.IsDefault);
        var english = languages.SingleOrDefault(x => x.Code == "en");
        if (english is null)
        {
            foreach (var language in languages.Where(x => x.IsDefault))
                language.IsDefault = false;
            english = new SiteLanguage
            {
                Code = "en",
                Name = "English",
                NativeName = "English",
                IsDefault = true,
                IsEnabled = true,
                DisplayOrder = languages.Count == 0 ? 0 : languages.Max(x => x.DisplayOrder) + 1
            };
            db.SiteLanguages.Add(english);
            await db.SaveChangesAsync(cancellationToken);
        }
        else if (!english.IsDefault || !english.IsEnabled || defaultLanguage?.Id != english.Id)
        {
            foreach (var language in languages.Where(x => x.Id != english.Id && x.IsDefault))
                language.IsDefault = false;
            english.IsDefault = true;
            english.IsEnabled = true;
            await db.SaveChangesAsync(cancellationToken);
        }

        var storedInterfaceTexts = await db.SiteInterfaceTextTranslations
            .Select(translation => new { translation.Key, translation.SiteLanguageId })
            .ToListAsync(cancellationToken);
        foreach (var language in languages.Append(english).DistinctBy(language => language.Id))
        {
            if (language.Code != "en" && !language.Code.StartsWith("pt", StringComparison.OrdinalIgnoreCase))
                continue;

            var defaults = SiteInterfaceTextCatalog.DefaultsFor(language.Code);
            foreach (var (key, value) in defaults)
            {
                if (storedInterfaceTexts.Any(item =>
                    item.Key == key && item.SiteLanguageId == language.Id))
                    continue;

                db.SiteInterfaceTextTranslations.Add(new SiteInterfaceTextTranslation
                {
                    Key = key,
                    SiteLanguageId = language.Id,
                    Value = value
                });
            }
        }

        var sections = await db.SiteSections
            .Include(x => x.Translations)
            .ToListAsync(cancellationToken);
        var hero = sections.SingleOrDefault(x => x.Key == "hero");
        var formerHome = sections.SingleOrDefault(x => x.Key == "home");
        var oldInitialOrder = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["home"] = 1,
            ["about"] = 2,
            ["technologies"] = 3,
            ["projects"] = 4,
            ["experience"] = 5,
            ["contact"] = 6
        };
        var sectionsWereInPreviousInitialOrder = formerHome is not null
            && sections.Count == oldInitialOrder.Count
            && sections.All(x => oldInitialOrder.TryGetValue(x.Key, out var order) && x.DisplayOrder == order);
        if (hero is null && formerHome is not null)
        {
            formerHome.Key = "hero";
            hero = formerHome;
        }

        foreach (var definition in SiteSectionCatalog.Sections)
        {
            var section = sections.SingleOrDefault(x => x.Key == definition.Key);
            if (section is null)
            {
                section = new SiteSection
                {
                    Key = definition.Key,
                    Route = definition.Route,
                    DisplayOrder = sections.Count == 0
                        ? definition.DisplayOrder
                        : sections.Max(x => x.DisplayOrder) + 1,
                    IsVisible = true,
                    ShowInNavigation = true,
                    IsProtected = true
                };
                sections.Add(section);
                db.SiteSections.Add(section);
            }
            else
            {
                section.Route = definition.Route;
                section.IsProtected = true;
            }

            if (sectionsWereInPreviousInitialOrder)
                section.DisplayOrder = definition.DisplayOrder;

            if (section.Translations.All(x => x.SiteLanguageId != english.Id))
            {
                section.Translations.Add(new SiteSectionTranslation
                {
                    SiteLanguageId = english.Id,
                    Title = definition.Title,
                    Description = InitialSectionDescription(definition.Key, english.Code),
                    NavigationLabel = definition.NavigationLabel,
                    ResumeButtonLabel = definition.Key == "hero" ? "Download résumé" : null
                });
            }
        }

        var settings = await db.SiteSettings
            .Include(x => x.Translations)
            .SingleOrDefaultAsync(cancellationToken);
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        if (settings.Translations.All(x => x.SiteLanguageId != english.Id))
        {
            settings.Translations.Add(new SiteSettingsTranslation
            {
                SiteLanguageId = english.Id,
                SiteName = ""
            });
        }

        if (!await db.ThemeSettings.AnyAsync(cancellationToken))
        {
            db.ThemeSettings.Add(new ThemeSettings
            {
                PrimaryColor1 = "#44210D",
                PrimaryColor2 = "#FFDCB5",
                PrimaryColor3 = "#C28239",
                FixedBlack = "#44210D",
                FixedWhite = "#FFDCB5"
            });
        }

        if (!await db.FontSettings.AnyAsync(cancellationToken))
            db.FontSettings.Add(new FontSettings());

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Portfolio structural records initialized.");
    }

    private static string? InitialSectionDescription(string sectionKey, string languageCode)
    {
        var isPortuguese = languageCode.StartsWith("pt", StringComparison.OrdinalIgnoreCase);
        return (sectionKey, isPortuguese) switch
        {
            ("projects", false) => "Explore selected work across different categories and technologies.",
            ("projects", true) => "Explore projetos selecionados de diferentes categorias e tecnologias.",
            ("technologies", false) => "Browse the tools and technologies used across selected projects.",
            ("technologies", true) => "Conheça as ferramentas e tecnologias utilizadas nos projetos selecionados.",
            ("experience", false) => "A selection of professional, learning, and community experiences.",
            ("experience", true) => "Uma seleção de experiências profissionais, acadêmicas e comunitárias.",
            ("contact", false) => "Feel free to get in touch and connect!",
            ("contact", true) => "Sinta-se à vontade para entrar em contato e se conectar!",
            _ => null
        };
    }
}
