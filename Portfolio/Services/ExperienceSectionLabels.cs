using Portfolio.Models;

namespace Portfolio.Services;

public sealed record ExperienceSectionLabels(
    string SectionDescription,
    string Loading,
    string LoadError,
    string EmptyState,
    string CategoryFilters,
    string AllCategories,
    string ViewDetails,
    string Close,
    string Period,
    string Current,
    string Details,
    string Gallery,
    string PreviousImage,
    string NextImage,
    string Of,
    string ViewPublication,
    string RelatedProjects,
    string ViewProjectDetails)
{
    private static readonly ExperienceSectionLabels English = new(
        "A selection of professional, learning, and community experiences.",
        "Loading experiences...",
        "Experiences could not be loaded.",
        "No public experiences are available yet.",
        "Filter experiences by category",
        "All experiences",
        "View details",
        "Close experience details",
        "Period",
        "Present",
        "Experience details",
        "Experience images",
        "Previous image",
        "Next image",
        "of",
        "View publication",
        "Related projects",
        "View project details");

    private static readonly ExperienceSectionLabels Portuguese = new(
        "Uma seleção de experiências profissionais, acadêmicas e comunitárias.",
        "Carregando experiências...",
        "Não foi possível carregar as experiências.",
        "Ainda não há experiências públicas disponíveis.",
        "Filtrar experiências por categoria",
        "Todas as experiências",
        "Ver detalhes",
        "Fechar detalhes da experiência",
        "Período",
        "Atual",
        "Detalhes da experiência",
        "Imagens da experiência",
        "Imagem anterior",
        "Próxima imagem",
        "de",
        "Ver publicação",
        "Projetos relacionados",
        "Ver detalhes do projeto");

    public static ExperienceSectionLabels ForLanguage(string? languageCode)
        => languageCode?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true
            ? Portuguese
            : English;

    public string? FormatPeriod(PublicExperienceView experience)
    {
        var start = ExperienceDuration.FormatMonthYear(experience.StartDate);
        var end = experience.IsCurrent
            ? Current
            : ExperienceDuration.FormatMonthYear(experience.EndDate);

        if (string.IsNullOrWhiteSpace(start))
            return string.IsNullOrWhiteSpace(end) ? null : end;

        return string.IsNullOrWhiteSpace(end)
            ? start
            : $"{start} — {end}";
    }

    public string? FormatCardDate(PublicExperienceView experience)
        => ExperienceDuration.FormatMonthYear(experience.EndDate ?? experience.StartDate);
}
