namespace Portfolio.Models;

public class Technology
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Url { get; set; }
    public int Order { get; set; }
    public List<ProjectTechnology> ProjectTechnologies { get; set; } = [];
    public List<WorkExperienceTechnology> WorkExperienceTechnologies { get; set; } = [];
    public int? TechnologyAreaId { get; set; }
    public TechnologyArea? TechnologyArea { get; set; }
    public int? IconAssetId { get; set; }
    public Asset? IconAsset { get; set; }
    public bool IsPortfolioTechnology { get; set; } = true;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public List<TechnologyTranslation> Translations { get; set; } = [];
}
