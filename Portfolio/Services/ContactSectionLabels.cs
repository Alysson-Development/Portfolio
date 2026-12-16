namespace Portfolio.Services;

public sealed record ContactSectionLabels(
    string ContactTitle,
    string SectionDescription,
    string CopyEmail,
    string DevelopedBy)
{
    private static readonly ContactSectionLabels English = new(
        "Contact",
        "Feel free to get in touch and connect!",
        "Copy email address",
        "Developed by");

    private static readonly ContactSectionLabels Portuguese = new(
        "Contato",
        "Sinta-se à vontade para entrar em contato e se conectar!",
        "Copiar endereço de e-mail",
        "Desenvolvido por");

    public static ContactSectionLabels ForLanguage(string? languageCode)
        => languageCode?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true
            ? Portuguese
            : English;
}
