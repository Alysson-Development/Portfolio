namespace Portfolio.Services;

public sealed record ProjectSectionLabels(
    string Description,
    string AllProjects,
    string Empty,
    string EmptyCategory,
    string CategoryFilters,
    string Carousel,
    string Details,
    string Repository,
    string Previous,
    string Next,
    string Loading,
    string ResultsCountPrefix,
    string LoadError)
{
    private static readonly ProjectSectionLabels English = new(
        "Explore selected work across different categories and technologies.",
        "All projects",
        "No projects are available yet.",
        "No published projects in this category.",
        "Filter projects by category",
        "Projects, horizontally scrollable",
        "Details",
        "Repository",
        "Previous projects",
        "Next projects",
        "Loading projects...",
        "Matching projects: ",
        "Projects could not be loaded.");

    private static readonly ProjectSectionLabels Portuguese = new(
        "Explore projetos selecionados de diferentes categorias e tecnologias.",
        "Todos os projetos",
        "Ainda não há projetos disponíveis.",
        "Não há projetos publicados nesta categoria.",
        "Filtrar projetos por categoria",
        "Projetos, rolagem horizontal",
        "Detalhes",
        "Repositório",
        "Projetos anteriores",
        "Próximos projetos",
        "Carregando projetos...",
        "Projetos correspondentes: ",
        "Não foi possível carregar os projetos.");

    public static ProjectSectionLabels ForLanguage(string? languageCode)
        => languageCode?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true
            ? Portuguese
            : English;
}
