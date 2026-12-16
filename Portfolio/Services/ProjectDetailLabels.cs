namespace Portfolio.Services;

public sealed record ProjectDetailLabels(
    string Loading,
    string LoadError,
    string NotFoundTitle,
    string NotFoundMessage,
    string BackToProjects,
    string Period,
    string Current,
    string Gallery,
    string PreviousMedia,
    string NextMedia,
    string Of,
    string Image,
    string Video,
    string MediaUnavailable,
    string Description,
    string Technologies,
    string PlayProject,
    string AccessProject,
    string Repository,
    string NoTechnologies,
    string ProjectInformation,
    string Home,
    string LanguageSelector)
{
    private static readonly ProjectDetailLabels English = new(
        "Loading project...",
        "The project could not be loaded right now.",
        "Project not found",
        "This project is unavailable or has not been published.",
        "Back to projects",
        "Period",
        "Present",
        "Project media",
        "Previous media",
        "Next media",
        "of",
        "Image",
        "YouTube video",
        "No media has been added to this project.",
        "Description",
        "Technologies",
        "Play",
        "Access",
        "Repository",
        "No public technologies are associated with this project.",
        "Project information",
        "Go to the homepage",
        "Site language");

    private static readonly ProjectDetailLabels Portuguese = new(
        "Carregando projeto...",
        "Não foi possível carregar o projeto agora.",
        "Projeto não encontrado",
        "Este projeto não está disponível ou não foi publicado.",
        "Voltar para projetos",
        "Período",
        "Atual",
        "Mídias do projeto",
        "Mídia anterior",
        "Próxima mídia",
        "de",
        "Imagem",
        "Vídeo do YouTube",
        "Nenhuma mídia foi adicionada a este projeto.",
        "Descrição",
        "Tecnologias",
        "Jogar",
        "Acessar",
        "Repositório",
        "Nenhuma tecnologia pública está associada a este projeto.",
        "Informações do projeto",
        "Ir para a página inicial",
        "Idioma do site");

    public static ProjectDetailLabels ForLanguage(string? languageCode)
        => languageCode?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true
            ? Portuguese
            : English;
}
