using Portfolio.Models;

namespace Portfolio.Services;

/// <summary>Derives a cover from ordered image media; videos are intentionally never candidates.</summary>
public static class MediaCoverSelector
{
    public static ProjectMedia? ForProject(IEnumerable<ProjectMedia> media) => ForImages(media);

    public static ExperienceMedia? ForExperience(IEnumerable<ExperienceMedia> media) => ForImages(media);

    public static TMedia? ForImages<TMedia>(IEnumerable<TMedia> media)
        where TMedia : IOrderedMedia => media
        .Where(x => x.MediaType == MediaType.Image && x.AssetId.HasValue)
        .OrderBy(x => x.DisplayOrder)
        .ThenBy(x => x.Id)
        .FirstOrDefault();
}
