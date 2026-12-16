namespace Portfolio.Components.Admin;

public sealed class AdminRichTextBlockModel
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<int, string?> Titles { get; set; } = [];
    public Dictionary<int, string?> Contents { get; set; } = [];
}

public sealed class AdminCategoryModel
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public Dictionary<int, string?> Names { get; set; } = [];
    public Dictionary<int, string?> Descriptions { get; set; } = [];
}
