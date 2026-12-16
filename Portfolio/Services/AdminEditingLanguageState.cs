namespace Portfolio.Services;

public sealed class AdminEditingLanguageState
{
    public int? SiteLanguageId { get; private set; }
    public event Action? Changed;
    public event Action? LanguagesChanged;

    public void Set(int? siteLanguageId)
    {
        if (SiteLanguageId == siteLanguageId) return;
        SiteLanguageId = siteLanguageId;
        Changed?.Invoke();
    }

    public void NotifyLanguagesChanged() => LanguagesChanged?.Invoke();
}
