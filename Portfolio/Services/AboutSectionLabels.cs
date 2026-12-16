namespace Portfolio.Services;

public sealed record AboutSectionLabels(
    string Loading,
    string LoadError,
    string EmptyState,
    string SoftSkillsHeading,
    string PersonalLanguagesHeading,
    string ProfileImageAlt,
    string ViewLanguageDetails,
    string CloseDialog,
    string Proficiency,
    string GeneralLevel,
    string Listening,
    string Reading,
    string Writing,
    string Speaking,
    string ViewCertificate,
    string CertificateAvailable,
    string NoCertificate,
    string BasicLevel,
    string IntermediateLevel,
    string AdvancedLevel)
{
    private static readonly AboutSectionLabels English = new(
        "Loading About section...",
        "The About section could not be loaded.",
        "No About content is available yet.",
        "Soft skills",
        "Personal languages",
        "Profile photo",
        "View proficiency details",
        "Close language details",
        "Proficiency",
        "General level",
        "Listening",
        "Reading",
        "Writing",
        "Speaking",
        "View certificate",
        "Certificate available.",
        "No certificate has been added.",
        "Basic",
        "Intermediate",
        "Advanced");

    private static readonly AboutSectionLabels Portuguese = new(
        "Carregando a seção Sobre...",
        "Não foi possível carregar a seção Sobre.",
        "Ainda não há conteúdo disponível para a seção Sobre.",
        "Habilidades comportamentais",
        "Idiomas pessoais",
        "Foto de perfil",
        "Ver níveis de proficiência",
        "Fechar detalhes do idioma",
        "Proficiência",
        "Nível geral",
        "Compreensão auditiva",
        "Leitura",
        "Escrita",
        "Conversação",
        "Ver certificado",
        "Certificado disponível.",
        "Nenhum certificado cadastrado.",
        "Básico",
        "Intermediário",
        "Avançado");

    public static AboutSectionLabels ForLanguage(string? languageCode)
        => languageCode?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true
            ? Portuguese
            : English;

    public string FormatLevel(string? level)
    {
        var value = level?.Trim();
        return value?.ToUpperInvariant() switch
        {
            "BASIC" => BasicLevel,
            "INTERMEDIATE" => IntermediateLevel,
            "ADVANCED" => AdvancedLevel,
            _ => value ?? ""
        };
    }
}
