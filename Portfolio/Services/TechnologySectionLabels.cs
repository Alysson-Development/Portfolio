namespace Portfolio.Services;

public sealed record TechnologySectionLabels(
    string SectionDescription,
    string Loading,
    string LoadError,
    string EmptyState,
    string OpenDetails,
    string Close)
{
    private static readonly TechnologySectionLabels English = new(
        "Browse the tools and technologies used across selected projects.",
        "Loading technologies...",
        "Technologies could not be loaded.",
        "No public technologies are available yet.",
        "View details for",
        "Close technology details");

    private static readonly TechnologySectionLabels Portuguese = new(
        "Conheça as ferramentas e tecnologias utilizadas nos projetos selecionados.",
        "Carregando tecnologias...",
        "Não foi possível carregar as tecnologias.",
        "Ainda não há tecnologias públicas disponíveis.",
        "Ver detalhes de",
        "Fechar detalhes da tecnologia");

    public static TechnologySectionLabels ForLanguage(string? languageCode)
        => languageCode?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true
            ? Portuguese
            : English;
}
