namespace Portfolio.Services;

public sealed class SiteInterfaceTextEdit
{
    public string Key { get; set; } = "";
    public string Group { get; set; } = "";
    public string Label { get; set; } = "";
    public bool Multiline { get; set; }
    public int MaxLength { get; set; }
    public Dictionary<int, string?> Values { get; set; } = [];
}

public interface ISiteInterfaceTextAdminService
{
    Task<IReadOnlyList<SiteInterfaceTextEdit>> GetTranslationsAsync(CancellationToken cancellationToken = default);
    Task SaveTranslationsAsync(IReadOnlyCollection<SiteInterfaceTextEdit> translations, CancellationToken cancellationToken = default);
}
