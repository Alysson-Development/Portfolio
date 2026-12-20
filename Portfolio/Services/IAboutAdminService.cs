namespace Portfolio.Services;

public interface IAboutAdminService
{
    Task<AboutEdit> GetAboutAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> SaveAboutAsync(AboutEdit input, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SoftSkillEdit>> GetSoftSkillsAsync(CancellationToken cancellationToken = default);
    Task SaveSoftSkillAsync(SoftSkillEdit input, CancellationToken cancellationToken = default);
    Task ReorderSoftSkillsAsync(IReadOnlyList<int> orderedSkillIds, CancellationToken cancellationToken = default);
    Task DeleteSoftSkillAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PersonalLanguageEdit>> GetPersonalLanguagesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> SavePersonalLanguageAsync(PersonalLanguageEdit input, CancellationToken cancellationToken = default);
    Task ReorderPersonalLanguagesAsync(IReadOnlyList<int> orderedLanguageIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> DeletePersonalLanguageAsync(int id, CancellationToken cancellationToken = default);
}
