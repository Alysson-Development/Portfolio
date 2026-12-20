namespace Portfolio.Services;

public interface IExperienceAdminService
{
    Task<IReadOnlyList<ExperienceCategoryEdit>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task SaveCategoryAsync(ExperienceCategoryEdit category, CancellationToken cancellationToken = default);
    Task ReorderCategoriesAsync(IReadOnlyList<int> orderedCategoryIds, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExperienceProjectPickerItem>> GetProjectOptionsAsync(int languageId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExperienceListItem>> GetExperiencesAsync(int languageId, CancellationToken cancellationToken = default);
    Task<ExperienceEdit> GetExperienceAsync(int experienceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> SaveExperienceAsync(ExperienceEdit experience, CancellationToken cancellationToken = default);
    Task ReorderExperiencesAsync(IReadOnlyList<int> orderedExperienceIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> DeleteExperienceAsync(int experienceId, CancellationToken cancellationToken = default);
}
