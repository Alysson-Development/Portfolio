namespace Portfolio.Services;

public interface IProjectAdminService
{
    Task<IReadOnlyList<ProjectCategoryEdit>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task SaveCategoryAsync(ProjectCategoryEdit category, CancellationToken cancellationToken = default);
    Task ReorderCategoriesAsync(IReadOnlyList<int> orderedCategoryIds, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectListItem>> GetProjectsAsync(int languageId, CancellationToken cancellationToken = default);
    Task<ProjectEdit> GetProjectAsync(int projectId, CancellationToken cancellationToken = default);
    Task SaveProjectAsync(ProjectEdit project, CancellationToken cancellationToken = default);
    Task ReorderProjectsAsync(IReadOnlyList<int> orderedProjectIds, CancellationToken cancellationToken = default);
    Task DeleteProjectAsync(int projectId, CancellationToken cancellationToken = default);
}
