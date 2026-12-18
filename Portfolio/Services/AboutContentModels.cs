using Portfolio.Models;

namespace Portfolio.Services;

public sealed class AboutEdit
{
    public int Id { get; set; }
    public int SummaryBlockId { get; set; }
    public int? ProfileAssetId { get; set; }
    public string? ProfileImageUrl { get; set; }
    public Dictionary<int, string?> SummaryTitleTranslations { get; set; } = [];
    public Dictionary<int, string?> SummaryTranslations { get; set; } = [];
    public List<AboutContentBlockEdit> ContentBlocks { get; set; } = [];
}

public sealed class AboutContentBlockEdit
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<int, AboutContentBlockTranslationEdit> Translations { get; set; } = [];
}

public sealed class AboutContentBlockTranslationEdit
{
    public string? Title { get; set; }
    public string Content { get; set; } = "";
}

public sealed class SoftSkillEdit
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public Dictionary<int, LocalizedTextEdit> Translations { get; set; } = [];
}

public sealed class PersonalLanguageTranslationEdit
{
    public string? Name { get; set; }
    public string? GeneralLevel { get; set; }
}

public sealed class PersonalLanguageEdit
{
    public int Id { get; set; }
    public bool IsNative { get; set; }
    public string GeneralLevel { get; set; } = "Basic";
    public string Listening { get; set; } = "Basic";
    public string Reading { get; set; } = "Basic";
    public string Writing { get; set; } = "Basic";
    public string Speaking { get; set; } = "Basic";
    public int? CertificateAssetId { get; set; }
    public string? CertificateUrl { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<int, PersonalLanguageTranslationEdit> Translations { get; set; } = [];
}

public sealed class AboutSectionView
{
    public string Title { get; set; } = "About";
    public string? ProfileImageUrl { get; set; }
    public string? SummaryTitle { get; set; }
    public string? Summary { get; set; }
    public IReadOnlyList<AboutContentBlockView> ContentBlocks { get; set; } = [];
    public IReadOnlyList<SoftSkillView> SoftSkills { get; set; } = [];
    public IReadOnlyList<PersonalLanguageView> Languages { get; set; } = [];
}

public sealed class AboutContentBlockView
{
    public string? Title { get; set; }
    public string Content { get; set; } = "";
}

public sealed class SoftSkillView
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}

public sealed class PersonalLanguageView
{
    public string Name { get; set; } = "";
    public bool IsNative { get; set; }
    public string GeneralLevel { get; set; } = "Basic";
    public string Listening { get; set; } = "Basic";
    public string Reading { get; set; } = "Basic";
    public string Writing { get; set; } = "Basic";
    public string Speaking { get; set; } = "Basic";
    public string? CertificateUrl { get; set; }
    public int Proficiency { get; set; }
}
