using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    [NotMapped]
    public string Title
    {
        get => Name;
        set => Name = value;
    }

    public string Organization { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
    public string? Url { get; set; }
    public int Order { get; set; }
    [NotMapped]
    public string? CategoryName { get; set; }
    public List<ProjectTechnology> ProjectTechnologies { get; set; } = [];

    public string? Slug { get; set; }
    public int? ProjectCategoryId { get; set; }
    public ProjectCategory? ProjectCategory { get; set; }
    public string? RepositoryUrl { get; set; }
    public string? PlayUrl { get; set; }
    public ProjectType Type { get; set; } = ProjectType.Software;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public List<ProjectTranslation> Translations { get; set; } = [];
    public List<ProjectContentBlock> ContentBlocks { get; set; } = [];
    public List<ProjectMedia> Media { get; set; } = [];
    public List<ExperienceProject> ExperienceProjects { get; set; } = [];

}

public enum ProjectType
{
    Software,
    Game
}

public class ProjectTechnology
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int TechnologyId { get; set; }
    public Technology Technology { get; set; } = null!;
    public Project Project { get; set; } = null!;
}
