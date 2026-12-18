using Portfolio.Models;

namespace Portfolio.Services;

public sealed record PublicHeroContent(
    string? SiteName,
    string? DisplayName,
    string? HeroTitle,
    string? HeroDescription,
    string? ResumeUrl,
    string? LogoUrl = null,
    string? ProfileImageUrl = null);

public sealed record PublicNavigationItem(string Route, string Label);

public sealed record PublicProjectCategory(int Id, string Slug, string Name, int DisplayOrder);

public sealed record PublicProjectDetail(
    int Id,
    string Slug,
    string Name,
    string? Organization,
    string? CategoryName,
    ProjectType Type,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Summary,
    string? PlayUrl,
    string? RepositoryUrl,
    IReadOnlyList<PublicProjectMedia> Media,
    IReadOnlyList<PublicProjectContentBlock> ContentBlocks,
    IReadOnlyList<PublicProjectTechnology> Technologies);

public sealed record PublicProjectMedia(MediaType Type, string Source, string? Caption, int DisplayOrder);

public sealed record PublicProjectContentBlock(string? Title, string Content, int DisplayOrder);

public sealed record PublicProjectTechnology(
    int Id,
    string Name,
    string? Description,
    string? CategoryName,
    string? IconUrl);

public sealed record PublicRelatedProject(
    int Id,
    string Slug,
    string Name,
    string? CategoryName,
    string? Summary,
    string? CoverUrl);

public sealed record PublicExperienceContentBlock(string? Title, string Content, int DisplayOrder);

public sealed record PublicExperienceMedia(string Source, string? Caption, int DisplayOrder);

public sealed record PublicSiteSection(
    string Key,
    string Route,
    string Title,
    string Description,
    string NavigationLabel,
    string ResumeButtonLabel,
    int DisplayOrder,
    bool ShowInNavigation);

public sealed record PublicExperienceView(
    int Id,
    string Position,
    string Company,
    DateOnly? StartDate,
    DateOnly? EndDate,
    bool IsCurrent,
    string? Summary,
    string? Details,
    int DisplayOrder,
    string? CategoryName = null,
    string? ImageUrl = null)
{
    public int? CategoryId { get; init; }
    public string? PostUrl { get; init; }
    public IReadOnlyList<PublicExperienceContentBlock> ContentBlocks { get; init; } = [];
    public IReadOnlyList<PublicExperienceMedia> Images { get; init; } = [];
    public IReadOnlyList<PublicRelatedProject> RelatedProjects { get; init; } = [];
}
