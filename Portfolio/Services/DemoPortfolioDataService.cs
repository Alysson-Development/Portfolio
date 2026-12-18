using Portfolio.Models;

namespace Portfolio.Services;

public sealed class DemoPortfolioDataService : IPublicPortfolioDataService
{
    private const int EnglishLanguageId = 1;
    private static readonly IReadOnlyList<SiteLanguage> Languages =
    [
        new()
        {
            Id = EnglishLanguageId,
            Code = "en",
            Name = "English",
            NativeName = "English",
            IsDefault = true,
            IsEnabled = true,
            DisplayOrder = 1
        }
    ];

    private static readonly IReadOnlyList<PublicProjectCategory> ProjectCategories =
    [
        new(1, "web-applications", "Web applications", 1),
        new(2, "mobile", "Mobile", 2),
        new(3, "data-visualization", "Data visualization", 3),
        new(4, "design-systems", "Design systems", 4),
        new(5, "automation", "Automation", 5),
        new(6, "apis", "APIs", 6),
        new(7, "games", "Games", 7)
    ];

    private static readonly IReadOnlyList<PortfolioTechnologyGroup> TechnologyGroups =
    [
        new()
        {
            Name = "Frontend",
            DisplayOrder = 1,
            Technologies =
            [
                Technology("Blazor", "/images/demo/icons/frontend.svg", 1, "Frontend"),
                Technology("React", "/images/demo/icons/frontend.svg", 2, "Frontend"),
                Technology("TypeScript", "/images/demo/icons/frontend.svg", 3, "Frontend")
            ]
        },
        new()
        {
            Name = "Backend",
            DisplayOrder = 2,
            Technologies =
            [
                Technology("ASP.NET Core", "/images/demo/icons/backend.svg", 1, "Backend"),
                Technology("C#", "/images/demo/icons/backend.svg", 2, "Backend"),
                Technology("REST APIs", "/images/demo/icons/backend.svg", 3, "Backend")
            ]
        },
        new()
        {
            Name = "Data",
            DisplayOrder = 3,
            Technologies =
            [
                Technology("PostgreSQL", "/images/demo/icons/data.svg", 1, "Data"),
                Technology("Entity Framework", "/images/demo/icons/data.svg", 2, "Data"),
                Technology("Redis", "/images/demo/icons/data.svg", 3, "Data")
            ]
        },
        new()
        {
            Name = "Tools",
            DisplayOrder = 4,
            Technologies =
            [
                Technology("Git", "/images/demo/icons/tools.svg", 1, "Tools"),
                Technology("Docker", "/images/demo/icons/tools.svg", 2, "Tools"),
                Technology("CI Workflows", "/images/demo/icons/tools.svg", 3, "Tools")
            ]
        }
    ];

    private static readonly IReadOnlyList<Project> DemoProjects =
    [
        DemoProject(1, "sample-dashboard", "Sample Dashboard", "Web applications", "A fictional analytics dashboard with placeholder charts and sample interface states.", "web-dashboard.svg", ["Blazor", "TypeScript", "PostgreSQL"]),
        DemoProject(2, "sample-pocket-planner", "Sample Pocket Planner", "Mobile", "A demonstration mobile planning concept with local-only sample content.", "mobile-planner.svg", ["React", "REST APIs", "Redis"]),
        DemoProject(3, "sample-data-atlas", "Sample Data Atlas", "Data visualization", "A fictional data explorer for previewing tables, filters, and visual summaries.", "data-atlas.svg", ["TypeScript", "PostgreSQL", "Entity Framework"]),
        DemoProject(4, "sample-design-kit", "Sample Design Kit", "Design systems", "A placeholder component library focused on accessible and consistent UI patterns.", "design-kit.svg", ["Blazor", "C#", "Git"]),
        DemoProject(5, "sample-workflow-runner", "Sample Workflow Runner", "Automation", "A fictional workflow tool with example jobs and nonfunctional demonstration links.", "workflow-runner.svg", ["ASP.NET Core", "Docker", "CI Workflows"]),
        DemoProject(6, "sample-catalog-api", "Sample Catalog API", "APIs", "A small imaginary API catalog used to fill the public project carousel.", "catalog-api.svg", ["C#", "REST APIs", "Entity Framework"]),
        DemoProject(7, "sample-arcade-game", "Sample Arcade Game", "Games", "A fictional arcade game used to preview the game action.", "workflow-runner.svg", ["Unity", "C#"], type: ProjectType.Game),
        DemoProject(8, "sample-unpublished-draft", "Sample Unpublished Draft", "Web applications", "A private fixture that must never appear in public results.", "web-dashboard.svg", ["Blazor"], isPublished: false)
    ];

    private static readonly IReadOnlyList<PublicExperienceView> Experiences =
    [
        new(
            1,
            "Demo Software Associate",
            "Sample Product Studio",
            new DateOnly(2024, 2, 1),
            new DateOnly(2025, 6, 1),
            false,
            "A fictional role used to preview the experience cards and details dialog.",
            "Sample responsibilities include building small interface prototypes and documenting imaginary product workflows.",
            1,
            "Sample project",
            "/images/demo/experience-studio.svg")
        {
            CategoryId = 1,
            ContentBlocks =
            [
                new("Responsibilities", "Built sample interface prototypes and documented fictional product workflows.", 1),
                new("Highlights", "Presented the imaginary work as a concise, accessible project summary.", 2)
            ],
            RelatedProjects =
            [
                new(
                    1,
                    "sample-dashboard",
                    "Sample Dashboard",
                    "Web applications",
                    "A fictional analytics dashboard with placeholder charts and sample interface states.",
                    "/images/demo/projects/web-dashboard.svg")
            ]
        },
        new(
            2,
            "Demo Learning Program",
            "Example Academy (fictional)",
            new DateOnly(2022, 1, 1),
            new DateOnly(2023, 5, 1),
            false,
            "A sample education entry for checking card spacing and date formatting.",
            "All organization names and experience details in this entry are fictional.",
            2,
            "Education",
            "/images/demo/experience-learning.svg")
        {
            CategoryId = 2,
            ContentBlocks =
            [
                new("Program", "A fictional learning program included to preview the full experience details.", 1)
            ]
        },
        new(
            3,
            "Demo Community Contributor",
            "Sample Open Community",
            new DateOnly(2021, 3, 1),
            new DateOnly(2022, 2, 1),
            false,
            "A fictional volunteer experience with a longer description.",
            "This sample demonstrates detailed experience content without referencing a real organization or contribution.",
            3,
            "Community",
            "/images/demo/experience-community.svg")
        {
            CategoryId = 3
        },
        new(
            4,
            "Demo Research Project",
            "Imaginary Data Lab",
            new DateOnly(2019, 8, 1),
            new DateOnly(2020, 4, 1),
            false,
            "A fictional research entry to provide another category and visual card.",
            "The example compares placeholder datasets and has no connection to real research.",
            4,
            "Research",
            "/images/demo/experience-research.svg")
        {
            CategoryId = 4
        }
    ];

    public DemoPortfolioDataService(IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
            throw new InvalidOperationException("Demo portfolio data is available only in Development.");
    }

    public Task<IReadOnlyList<SiteLanguage>> GetSiteLanguagesAsync()
        => Task.FromResult(Languages);

    public Task<PublicHeroContent?> GetPublicHeroContentAsync(int? siteLanguageId, int? defaultLanguageId)
        => Task.FromResult<PublicHeroContent?>(new(
            "Sample Portfolio",
            "Alex Demo",
            "Software developer · sample profile",
            "This fictional portfolio preview uses local demonstration content. No real person, client, or employer is represented.",
            null,
            null,
            "/images/demo/profile.svg"));

    public Task<IReadOnlyList<PublicSiteSection>> GetPublicSectionsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => Task.FromResult<IReadOnlyList<PublicSiteSection>>(
            SiteSectionCatalog.Sections
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new PublicSiteSection(
                    x.Key,
                    x.Route,
                    x.Title,
                    "",
                    x.NavigationLabel,
                    "",
                    x.DisplayOrder,
                    true))
                .ToList());

    public Task<IReadOnlyDictionary<string, string>> GetPublicInterfaceTextsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => Task.FromResult(SiteInterfaceTextCatalog.DefaultsFor(
            siteLanguageId == 2 ? "pt" : "en"));

    public async Task<IReadOnlyList<PublicNavigationItem>> GetPublicNavigationAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => (await GetPublicSectionsAsync(siteLanguageId, defaultLanguageId))
            .Where(x => x.ShowInNavigation)
            .OrderBy(x => x.DisplayOrder)
            .Select(x => new PublicNavigationItem(x.Route, x.NavigationLabel))
            .ToList();

    public Task<AboutSectionView> GetAboutSectionAsync(int? siteLanguageId = null)
        => Task.FromResult(new AboutSectionView
        {
            Title = "About",
            ProfileImageUrl = "/images/demo/profile.svg",
            SummaryTitle = "A fictional profile",
            Summary = "This sample biography is intentionally generic and exists only to preview the public layout.",
            ContentBlocks =
            [
                new()
                {
                    Title = "Approach",
                    Content = "Small, accessible interfaces; clear boundaries; and maintainable software are the themes in this demonstration."
                },
                new()
                {
                    Title = "Currently exploring",
                    Content = "The content here is placeholder copy for checking translated blocks, spacing, and responsive behavior."
                }
            ],
            SoftSkills =
            [
                new() { Name = "Communication", Description = "A sample description for the soft-skills list." },
                new() { Name = "Problem solving", Description = "Placeholder copy demonstrating the card layout." },
                new() { Name = "Collaboration", Description = "Fictional content for preview purposes only." }
            ],
            Languages =
            [
                PersonalLanguage("English", "Advanced", 90, isNative: true),
                PersonalLanguage("Spanish", "Intermediate", 66),
                PersonalLanguage("French", "Basic", 34)
            ]
        });

    public Task<IReadOnlyList<ContactLinkView>> GetContactLinksAsync(int? siteLanguageId = null)
        => Task.FromResult<IReadOnlyList<ContactLinkView>>(
        [
            new() { Id = 1, Name = "Demo email", Url = "mailto:hello@demo.invalid", DisplayOrder = 1 },
            new() { Id = 2, Name = "Demo website", Url = "https://demo.invalid/website", DisplayOrder = 2 },
            new() { Id = 3, Name = "Demo repository", Url = "https://demo.invalid/repository", DisplayOrder = 3 }
        ]);

    public Task<List<Project>> GetProjectsAsync(int? siteLanguageId = null)
        => Task.FromResult(DemoProjects
            .Where(project => project.IsPublished)
            .OrderByDescending(project => project.IsFeatured)
            .ThenBy(project => project.DisplayOrder)
            .ThenBy(project => project.Id)
            .ToList());

    public Task<PublicProjectDetail?> GetProjectDetailsAsync(
        string? slug,
        int? siteLanguageId,
        int? defaultLanguageId)
    {
        var project = PublicProjectRoutes.IsValidSlug(slug)
            ? DemoProjects.FirstOrDefault(item => item.IsPublished && item.Slug == slug)
            : null;
        if (project is null)
            return Task.FromResult<PublicProjectDetail?>(null);

        var contentBlocks = project.ContentBlocks
            .OrderBy(block => block.DisplayOrder)
            .ThenBy(block => block.Id)
            .Select(block =>
            {
                var translation = block.Translations.FirstOrDefault(item => item.SiteLanguageId == EnglishLanguageId);
                return new PublicProjectContentBlock(translation?.Title, translation?.Content ?? "", block.DisplayOrder);
            })
            .Where(block => !string.IsNullOrWhiteSpace(block.Title) || !string.IsNullOrWhiteSpace(block.Content))
            .ToList();

        var media = project.Media
            .OrderBy(item => item.DisplayOrder)
            .ThenBy(item => item.Id)
            .Select(item =>
            {
                if (item.MediaType == MediaType.Image
                    && item.Asset is { Kind: AssetKind.Image, DeletionStatus: AssetDeletionStatus.Active })
                {
                    var source = PublicProjectUrls.NormalizeResourceUrl(item.Asset.BlobUrl);
                    return source is null
                        ? null
                        : new PublicProjectMedia(item.MediaType, source, item.Caption, item.DisplayOrder);
                }

                if (item.MediaType == MediaType.YouTube
                    && ExternalMediaValidator.TryNormalizeYouTubeEmbedUrl(item.ExternalUrl, out var embedUrl))
                    return new PublicProjectMedia(item.MediaType, embedUrl, item.Caption, item.DisplayOrder);

                return null;
            })
            .Where(item => item is not null)
            .Select(item => item!)
            .ToList();

        var technologies = project.ProjectTechnologies
            .Where(relation => relation.Technology.IsActive)
            .OrderBy(relation => relation.Technology.DisplayOrder)
            .ThenBy(relation => relation.Technology.Id)
            .Select(relation =>
            {
                var technology = relation.Technology;
                var translation = technology.Translations.FirstOrDefault(item => item.SiteLanguageId == EnglishLanguageId);
                var areaTranslation = technology.TechnologyArea?.Translations
                    .FirstOrDefault(item => item.SiteLanguageId == EnglishLanguageId);
                return new PublicProjectTechnology(
                    technology.Id,
                    translation?.Name ?? technology.Name,
                    translation?.Description,
                    areaTranslation?.Name ?? technology.Category,
                    PublicProjectUrls.NormalizeResourceUrl(technology.Icon));
            })
            .Where(technology => !string.IsNullOrWhiteSpace(technology.Name))
            .ToList();

        return Task.FromResult<PublicProjectDetail?>(new PublicProjectDetail(
            project.Id,
            project.Slug!,
            project.Name,
            project.Organization,
            project.CategoryName,
            project.Type,
            project.StartDate,
            project.EndDate,
            project.Description,
            PublicProjectUrls.NormalizeExternalHttpUrl(project.PlayUrl),
            PublicProjectUrls.NormalizeExternalHttpUrl(project.RepositoryUrl),
            media,
            contentBlocks,
            technologies));
    }

    public Task<IReadOnlyList<PublicProjectCategory>> GetProjectCategoriesAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => Task.FromResult<IReadOnlyList<PublicProjectCategory>>(ProjectCategories
            .Where(category => DemoProjects.Any(project =>
                project.IsPublished && project.ProjectCategoryId == category.Id))
            .OrderBy(category => category.DisplayOrder)
            .ToList());

    public Task<List<PublicExperienceView>> GetExperiencesAsync(int? siteLanguageId = null)
        => Task.FromResult(Experiences.ToList());

    public Task<IReadOnlyList<PortfolioTechnologyGroup>> GetPortfolioTechnologyGroupsAsync(
        int? siteLanguageId,
        int? defaultLanguageId)
        => Task.FromResult(TechnologyGroups);

    private static Project DemoProject(
        int id,
        string slug,
        string title,
        string category,
        string description,
        string imageName,
        string[] technologyNames,
        bool isPublished = true,
        ProjectType type = ProjectType.Software)
    {
        var technologies = TechnologyGroups
            .SelectMany(x => x.Technologies)
            .Where(x => technologyNames.Contains(x.Name, StringComparer.Ordinal))
            .ToList();
        var imageUrl = $"/images/demo/projects/{imageName}";
        var projectMedia = new List<ProjectMedia>
        {
            DemoProjectImage(id * 100 + 1, id, imageUrl, $"{title} cover", 0)
        };
        if (id == 1)
            projectMedia.Add(DemoProjectImage(id * 100 + 2, id, "/images/demo/projects/dashboard-details.svg", "Dashboard detail", 1));

        return new Project
        {
            Id = id,
            Name = title,
            Slug = slug,
            ProjectCategoryId = id,
            RepositoryUrl = $"https://demo.invalid/repositories/{slug}",
            PlayUrl = $"https://demo.invalid/projects/{slug}",
            Type = type,
            Organization = "Demo destination · sample data only",
            Description = description,
            Image = imageUrl,
            Url = $"https://demo.invalid/projects/{slug}",
            CategoryName = category,
            Order = id,
            DisplayOrder = id,
            IsFeatured = id == 1,
            IsPublished = isPublished,
            StartDate = new DateOnly(2024, 1, 1).AddMonths(id - 1),
            EndDate = new DateOnly(2024, 3, 1).AddMonths(id - 1),
            Translations =
            [
                new ProjectTranslation
                {
                    SiteLanguageId = EnglishLanguageId,
                    Name = title,
                    Organization = "Demo destination · sample data only",
                    ShortDescription = description
                }
            ],
            ContentBlocks =
            [
                DemoContentBlock(id * 100 + 1, 0, "Overview", description),
                DemoContentBlock(
                    id * 100 + 2,
                    1,
                    "Sample implementation",
                    $"This fictional {category.ToLowerInvariant()} project exists only to preview the public details layout. Its content and links are demonstrations, not a real product.")
            ],
            Media = projectMedia,
            ProjectTechnologies = technologies
                .Select((technology, index) => new ProjectTechnology
                {
                    Id = id * 10 + index,
                    ProjectId = id,
                    TechnologyId = technology.Id,
                    Technology = technology
                })
                .ToList()
        };
    }

    private static ProjectMedia DemoProjectImage(int mediaId, int projectId, string imageUrl, string caption, int order)
        => new()
        {
            Id = mediaId,
            ProjectId = projectId,
            MediaType = MediaType.Image,
            AssetId = mediaId,
            Asset = new Asset
            {
                Id = mediaId,
                BlobUrl = imageUrl,
                OriginalFileName = Path.GetFileName(imageUrl),
                ContentType = "image/svg+xml",
                Kind = AssetKind.Image,
                DeletionStatus = AssetDeletionStatus.Active
            },
            Caption = caption,
            DisplayOrder = order
        };

    private static ProjectContentBlock DemoContentBlock(int id, int order, string title, string content)
        => new()
        {
            Id = id,
            DisplayOrder = order,
            Translations =
            [
                new ProjectContentBlockTranslation
                {
                    Id = id,
                    ProjectContentBlockId = id,
                    SiteLanguageId = EnglishLanguageId,
                    Title = title,
                    Content = content
                }
            ]
        };

    private static Technology Technology(string name, string icon, int order, string category)
        => new()
        {
            Id = (category switch
            {
                "Frontend" => 100,
                "Backend" => 200,
                "Data" => 300,
                "Tools" => 400,
                _ => 900
            }) + order,
            Name = name,
            Icon = icon,
            Category = category,
            Order = order,
            DisplayOrder = order,
            IsActive = true,
            IsPortfolioTechnology = true,
            Translations =
            [
                new TechnologyTranslation
                {
                    SiteLanguageId = EnglishLanguageId,
                    Name = name,
                    Description = $"Sample {name} technology for demonstration projects."
                }
            ],
            TechnologyArea = new TechnologyArea
            {
                Id = category switch
                {
                    "Frontend" => 100,
                    "Backend" => 200,
                    "Data" => 300,
                    "Tools" => 400,
                    _ => 900
                },
                IsActive = true,
                Translations =
                [
                    new TechnologyAreaTranslation
                    {
                        SiteLanguageId = EnglishLanguageId,
                        Name = category
                    }
                ]
            }
        };

    private static PersonalLanguageView PersonalLanguage(string name, string level, int proficiency, bool isNative = false)
        => new()
        {
            Name = name,
            IsNative = isNative,
            GeneralLevel = level,
            Listening = level,
            Reading = level,
            Writing = level,
            Speaking = level,
            Proficiency = proficiency
        };
}
