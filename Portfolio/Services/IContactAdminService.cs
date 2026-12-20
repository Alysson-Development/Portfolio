namespace Portfolio.Services;

public interface IContactAdminService
{
    Task<IReadOnlyList<ContactLinkListItem>> GetContactLinksAsync(
        int? siteLanguageId = null,
        CancellationToken cancellationToken = default);

    Task SaveContactLinkAsync(ContactLinkEdit contact, CancellationToken cancellationToken = default);
    Task ReorderContactLinksAsync(IReadOnlyList<int> orderedContactIds, CancellationToken cancellationToken = default);
    Task DeleteContactLinkAsync(int contactLinkId, CancellationToken cancellationToken = default);
}
