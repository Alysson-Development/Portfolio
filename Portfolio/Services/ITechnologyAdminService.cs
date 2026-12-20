using Portfolio.Models;

namespace Portfolio.Services;

public interface ITechnologyAdminService
{
    Task<IReadOnlyList<TechnologyAreaEdit>> GetAreasAsync(CancellationToken cancellationToken = default);
    Task SaveAreaAsync(TechnologyAreaEdit area, CancellationToken cancellationToken = default);
    Task ReorderAreasAsync(IReadOnlyList<int> orderedAreaIds, CancellationToken cancellationToken = default);
    Task DeleteAreaAsync(int areaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TechnologyEdit>> GetTechnologiesAsync(int languageId, CancellationToken cancellationToken = default);
    Task SaveTechnologyAsync(TechnologyEdit technology, CancellationToken cancellationToken = default);
    Task ReorderTechnologiesAsync(int technologyAreaId, IReadOnlyList<int> orderedTechnologyIds, CancellationToken cancellationToken = default);
    Task DeleteTechnologyAsync(int technologyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Technology>> GetTechnologyPickerItemsAsync(int languageId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PortfolioTechnologyGroup>> GetPortfolioTechnologyGroupsAsync(int languageId, CancellationToken cancellationToken = default);
}
