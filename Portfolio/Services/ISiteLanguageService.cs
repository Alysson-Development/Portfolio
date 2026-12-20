using Portfolio.Models;

namespace Portfolio.Services;

public interface ISiteLanguageService
{
    Task<IReadOnlyList<SiteLanguage>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SiteLanguage?> GetDefaultAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(SiteLanguage language, CancellationToken cancellationToken = default);
    Task ReorderAsync(IReadOnlyList<int> orderedLanguageIds, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
