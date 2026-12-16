using Portfolio.Models;

namespace Portfolio.Services;

public sealed class TechnologyAreaEdit
{
    public int Id { get; set; }
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public Dictionary<int, LocalizedTextEdit> Translations { get; set; } = [];
}

public sealed class TechnologyEdit
{
    public int Id { get; set; }
    public int? TechnologyAreaId { get; set; }
    public int? IconAssetId { get; set; }
    public string? IconUrl { get; set; }
    public string? Url { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPortfolioTechnology { get; set; } = true;
    public Dictionary<int, LocalizedTextEdit> Translations { get; set; } = [];
    public string Name { get; set; } = "";
    public string CategoryName { get; set; } = "";
}

public sealed class ProjectCategoryEdit
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public Dictionary<int, LocalizedTextEdit> Translations { get; set; } = [];
}

public sealed class ProjectTranslationEdit
{
    public string Name { get; set; } = "";
    public string? Organization { get; set; }
    public string? ShortDescription { get; set; }
}

public sealed class ProjectContentBlockEdit
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<int, ProjectContentBlockTranslationEdit> Translations { get; set; } = [];
}

public sealed class ProjectContentBlockTranslationEdit
{
    public string? Title { get; set; }
    public string Content { get; set; } = "";
}

public sealed class ProjectEdit
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public int? ProjectCategoryId { get; set; }
    public ProjectType Type { get; set; } = ProjectType.Software;
    public string? RepositoryUrl { get; set; }
    public string? PlayUrl { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<int, ProjectTranslationEdit> Translations { get; set; } = [];
    public List<ProjectContentBlockEdit> ContentBlocks { get; set; } = [];
    public List<ProjectMedia> Media { get; set; } = [];
    public List<int> TechnologyIds { get; set; } = [];
}

public sealed class ProjectListItem
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Organization { get; set; }
    public string? CategoryName { get; set; }
    public string? CoverUrl { get; set; }
    public int TechnologyCount { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
}

public sealed class ExperienceCategoryEdit
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public Dictionary<int, LocalizedTextEdit> Translations { get; set; } = [];
}

public sealed class ExperienceTranslationEdit
{
    public string? Name { get; set; }
    public string? Institution { get; set; }
    public string? ShortDescription { get; set; }
}

public sealed class ExperienceContentBlockTranslationEdit
{
    public string? Title { get; set; }
    public string Content { get; set; } = "";
}

public sealed class ExperienceContentBlockEdit
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<int, ExperienceContentBlockTranslationEdit> Translations { get; set; } = [];
}

public sealed class ExperienceEdit
{
    public int Id { get; set; }
    public int? ExperienceCategoryId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = "Planned";
    public string? ExternalUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; }
    public Dictionary<int, ExperienceTranslationEdit> Translations { get; set; } = [];
    public List<ExperienceContentBlockEdit> ContentBlocks { get; set; } = [];
    public List<ExperienceMedia> Media { get; set; } = [];
    public List<int> ProjectIds { get; set; } = [];
}

public sealed class ExperienceListItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Institution { get; set; }
    public string? CategoryName { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = "Planned";
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; }
    public int ProjectCount { get; set; }
    public string? CoverUrl { get; set; }
}

public sealed class ExperienceProjectPickerItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? CategoryName { get; set; }
}

public sealed class PortfolioTechnologyGroup
{
    public string Name { get; set; } = "";
    public int DisplayOrder { get; set; }
    public List<Technology> Technologies { get; set; } = [];
}

public sealed class LocalizedTextEdit
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}
