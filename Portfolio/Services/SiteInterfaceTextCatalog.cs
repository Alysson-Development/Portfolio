namespace Portfolio.Services;

public sealed record SiteInterfaceTextDefinition(
    string Key,
    string Group,
    string Label,
    bool Multiline,
    int MaxLength,
    string EnglishDefault,
    string PortugueseDefault);

public static class SiteInterfaceTextCatalog
{
    public static IReadOnlyList<SiteInterfaceTextDefinition> Definitions { get; } =
    [
        new("projects.allProjects", "Projects", "All projects", false, 120, "All projects", "Todos os projetos"),
        new("projects.empty", "Projects", "Empty state", true, 500, "No projects are available yet.", "Ainda não há projetos disponíveis."),
        new("projects.emptyCategory", "Projects", "Empty category", true, 500, "No published projects in this category.", "Não há projetos publicados nesta categoria."),
        new("projects.categoryFilters", "Projects", "Category filters accessibility label", false, 200, "Filter projects by category", "Filtrar projetos por categoria"),
        new("projects.carousel", "Projects", "Carousel accessibility label", false, 200, "Projects, horizontally scrollable", "Projetos, rolagem horizontal"),
        new("projects.repository", "Projects", "Repository button", false, 80, "Repository", "Repositório"),
        new("projects.previous", "Projects", "Previous projects", false, 120, "Previous projects", "Projetos anteriores"),
        new("projects.next", "Projects", "Next projects", false, 120, "Next projects", "Próximos projetos"),
        new("projects.loading", "Projects", "Loading message", false, 300, "Loading projects...", "Carregando projetos..."),
        new("projects.resultsCountPrefix", "Projects", "Results count prefix", false, 120, "Matching projects: ", "Projetos correspondentes: "),
        new("projects.loadError", "Projects", "Load error", true, 500, "Projects could not be loaded.", "Não foi possível carregar os projetos."),

        new("projectDetails.loading", "Project details", "Loading message", false, 300, "Loading project...", "Carregando projeto..."),
        new("projectDetails.loadError", "Project details", "Load error", true, 500, "The project could not be loaded right now.", "Não foi possível carregar o projeto agora."),
        new("projectDetails.notFoundTitle", "Project details", "Not found title", false, 160, "Project not found", "Projeto não encontrado"),
        new("projectDetails.notFoundMessage", "Project details", "Not found message", true, 500, "This project is unavailable or has not been published.", "Este projeto não está disponível ou não foi publicado."),
        new("projectDetails.backToProjects", "Project details", "Back to projects", false, 120, "Back to projects", "Voltar para projetos"),
        new("projectDetails.period", "Project details", "Period label", false, 80, "Period", "Período"),
        new("projectDetails.current", "Project details", "Current period", false, 80, "Present", "Atual"),
        new("projectDetails.gallery", "Project details", "Gallery accessibility label", false, 160, "Project media", "Mídias do projeto"),
        new("projectDetails.previousMedia", "Project details", "Previous media", false, 120, "Previous media", "Mídia anterior"),
        new("projectDetails.nextMedia", "Project details", "Next media", false, 120, "Next media", "Próxima mídia"),
        new("projectDetails.viewFullscreenImage", "Project details", "View image fullscreen", false, 160, "View image fullscreen", "Ver imagem em tela cheia"),
        new("projectDetails.closeFullscreenImage", "Project details", "Close fullscreen image", false, 160, "Close fullscreen image", "Fechar imagem em tela cheia"),
        new("projectDetails.zoomIn", "Project details", "Zoom in image", false, 80, "Zoom in", "Aumentar zoom"),
        new("projectDetails.zoomOut", "Project details", "Zoom out image", false, 80, "Zoom out", "Diminuir zoom"),
        new("projectDetails.of", "Project details", "Slide count separator", false, 20, "of", "de"),
        new("projectDetails.image", "Project details", "Image type", false, 80, "Image", "Imagem"),
        new("projectDetails.video", "Project details", "Video type", false, 80, "YouTube video", "Vídeo do YouTube"),
        new("projectDetails.mediaUnavailable", "Project details", "No media message", true, 500, "No media has been added to this project.", "Nenhuma mídia foi adicionada a este projeto."),
        new("projectDetails.description", "Project details", "Description heading", false, 120, "Description", "Descrição"),
        new("projectDetails.technologies", "Project details", "Technologies heading", false, 120, "Technologies", "Tecnologias"),
        new("projectDetails.access", "Project details", "Access button", false, 80, "Access", "Acessar"),
        new("projectDetails.repository", "Project details", "Repository button", false, 80, "Repository", "Repositório"),
        new("projectDetails.noTechnologies", "Project details", "No technologies message", true, 500, "No public technologies are associated with this project.", "Nenhuma tecnologia pública está associada a este projeto."),
        new("projectDetails.information", "Project details", "Project information accessibility label", false, 160, "Project information", "Informações do projeto"),
        new("projectDetails.home", "Project details", "Home link accessibility label", false, 160, "Go to the homepage", "Ir para a página inicial"),
        new("projectDetails.languageSelector", "Project details", "Language selector accessibility label", false, 160, "Site language", "Idioma do site"),

        new("technologies.loading", "Technologies", "Loading message", false, 300, "Loading technologies...", "Carregando tecnologias..."),
        new("technologies.loadError", "Technologies", "Load error", true, 500, "Technologies could not be loaded.", "Não foi possível carregar as tecnologias."),
        new("technologies.emptyState", "Technologies", "Empty state", true, 500, "No public technologies are available yet.", "Ainda não há tecnologias públicas disponíveis."),
        new("technologies.openDetails", "Technologies", "Open details accessibility label", false, 200, "View details for", "Ver detalhes de"),
        new("technologies.close", "Technologies", "Close details", false, 160, "Close technology details", "Fechar detalhes da tecnologia"),

        new("experience.loading", "Experience", "Loading message", false, 300, "Loading experiences...", "Carregando experiências..."),
        new("experience.loadError", "Experience", "Load error", true, 500, "Experiences could not be loaded.", "Não foi possível carregar as experiências."),
        new("experience.emptyState", "Experience", "Empty state", true, 500, "No public experiences are available yet.", "Ainda não há experiências públicas disponíveis."),
        new("experience.categoryFilters", "Experience", "Category filters accessibility label", false, 200, "Filter experiences by category", "Filtrar experiências por categoria"),
        new("experience.allCategories", "Experience", "All categories", false, 120, "All experiences", "Todas as experiências"),
        new("experience.viewDetails", "Experience", "View details", false, 120, "View details", "Ver detalhes"),
        new("experience.close", "Experience", "Close details", false, 200, "Close experience details", "Fechar detalhes da experiência"),
        new("experience.period", "Experience", "Period label", false, 80, "Period", "Período"),
        new("experience.current", "Experience", "Current period", false, 80, "Present", "Atual"),
        new("experience.details", "Experience", "Details heading", false, 160, "Experience details", "Detalhes da experiência"),
        new("experience.gallery", "Experience", "Image gallery accessibility label", false, 160, "Experience images", "Imagens da experiência"),
        new("experience.previousImage", "Experience", "Previous image", false, 120, "Previous image", "Imagem anterior"),
        new("experience.nextImage", "Experience", "Next image", false, 120, "Next image", "Próxima imagem"),
        new("experience.viewFullscreenImage", "Experience", "View image fullscreen", false, 160, "View image fullscreen", "Ver imagem em tela cheia"),
        new("experience.closeFullscreenImage", "Experience", "Close fullscreen image", false, 160, "Close fullscreen image", "Fechar imagem em tela cheia"),
        new("experience.zoomIn", "Experience", "Zoom in image", false, 80, "Zoom in", "Aumentar zoom"),
        new("experience.zoomOut", "Experience", "Zoom out image", false, 80, "Zoom out", "Diminuir zoom"),
        new("experience.of", "Experience", "Slide count separator", false, 20, "of", "de"),
        new("experience.viewPublication", "Experience", "View publication button", false, 160, "View publication", "Ver publicação"),
        new("experience.relatedProjects", "Experience", "Related projects heading", false, 160, "Related projects", "Projetos relacionados"),
        new("experience.viewProjectDetails", "Experience", "View project details", false, 160, "View project details", "Ver detalhes do projeto"),

        new("about.loading", "About", "Loading message", false, 300, "Loading About section...", "Carregando a seção Sobre..."),
        new("about.loadError", "About", "Load error", true, 500, "The About section could not be loaded.", "Não foi possível carregar a seção Sobre."),
        new("about.emptyState", "About", "Empty state", true, 500, "No About content is available yet.", "Ainda não há conteúdo disponível para a seção Sobre."),
        new("about.softSkillsHeading", "About", "Soft skills heading", false, 120, "Soft skills", "Habilidades comportamentais"),
        new("about.personalLanguagesHeading", "About", "Languages heading", false, 120, "Personal languages", "Idiomas pessoais"),
        new("about.nativeLanguage", "About", "Native language badge", false, 80, "Native", "Nativo"),
        new("about.profileImageAlt", "About", "Profile image alternative text", false, 120, "Profile photo", "Foto de perfil"),
        new("about.viewLanguageDetails", "About", "View language details", false, 160, "View proficiency details", "Ver níveis de proficiência"),
        new("about.closeDialog", "About", "Close dialog", false, 120, "Close language details", "Fechar detalhes do idioma"),
        new("about.proficiency", "About", "Proficiency label", false, 100, "Proficiency", "Proficiência"),
        new("about.generalLevel", "About", "General level", false, 120, "General level", "Nível geral"),
        new("about.listening", "About", "Listening level", false, 120, "Listening", "Compreensão auditiva"),
        new("about.reading", "About", "Reading level", false, 120, "Reading", "Leitura"),
        new("about.writing", "About", "Writing level", false, 120, "Writing", "Escrita"),
        new("about.speaking", "About", "Speaking level", false, 120, "Speaking", "Conversação"),
        new("about.viewCertificate", "About", "View certificate", false, 120, "View certificate", "Ver certificado"),
        new("about.certificateAvailable", "About", "Certificate available", false, 200, "Certificate available.", "Certificado disponível."),
        new("about.noCertificate", "About", "No certificate", false, 200, "No certificate has been added.", "Nenhum certificado cadastrado."),
        new("about.basicLevel", "About", "Basic level", false, 80, "Basic", "Básico"),
        new("about.intermediateLevel", "About", "Intermediate level", false, 80, "Intermediate", "Intermediário"),
        new("about.advancedLevel", "About", "Advanced level", false, 80, "Advanced", "Avançado"),

        new("contact.title", "Contact", "Section title fallback", false, 120, "Contact", "Contato"),
        new("contact.copyEmail", "Contact", "Copy email button", false, 160, "Copy email address", "Copiar endereço de e-mail"),
        new("contact.emailCopied", "Contact", "Email copied message", false, 200, "Email address copied.", "Endereço de e-mail copiado."),
        new("contact.emailCopyFailed", "Contact", "Email copy error", false, 200, "Could not copy the email address.", "Não foi possível copiar o endereço de e-mail."),
        new("contact.developedBy", "Contact", "Footer credit", false, 120, "Developed by", "Desenvolvido por"),
        new("navigation.primary", "Navigation", "Navigation accessibility label", false, 120, "Primary navigation", "Navegação principal"),
        new("navigation.homeLink", "Navigation", "Home link accessibility label", false, 160, "Go to Home", "Ir para a página inicial"),
        new("navigation.languageSelector", "Navigation", "Language selector accessibility label", false, 160, "Site language", "Idioma do site"),
        new("hero.profileImageAlt", "Home", "Profile image alternative text", false, 120, "Profile image", "Imagem de perfil"),
        new("hero.nextSectionPrefix", "Home", "Next section accessibility prefix", false, 100, "Scroll to", "Ir para"),
        new("home.loading", "Home", "Loading message", false, 300, "Loading portfolio content…", "Carregando o conteúdo do portfólio…"),
        new("home.loadError", "Home", "Load error", true, 500, "Portfolio sections could not be loaded.", "Não foi possível carregar as seções do portfólio.")
    ];

    public static IReadOnlyDictionary<string, string> DefaultsFor(string languageCode)
    {
        var isPortuguese = languageCode.StartsWith("pt", StringComparison.OrdinalIgnoreCase);
        return Definitions.ToDictionary(
            definition => definition.Key,
            definition => isPortuguese ? definition.PortugueseDefault : definition.EnglishDefault,
            StringComparer.Ordinal);
    }

    public static string Text(IReadOnlyDictionary<string, string> values, string key)
        => values.TryGetValue(key, out var value) ? value : "";

    public static string AccessLabel(IReadOnlyDictionary<string, string> values, string key)
    {
        var value = Text(values, key);
        var normalized = value.Trim();
        if (string.Equals(normalized, "Details", StringComparison.OrdinalIgnoreCase)
            || string.Equals(normalized, "Play", StringComparison.OrdinalIgnoreCase))
            return "Access";
        if (string.Equals(normalized, "Detalhes", StringComparison.OrdinalIgnoreCase)
            || string.Equals(normalized, "Jogar", StringComparison.OrdinalIgnoreCase))
            return "Acessar";
        return value;
    }
}
