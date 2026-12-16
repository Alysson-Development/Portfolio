namespace Portfolio.Services;

public sealed class PersistenceAvailability : IPersistenceAvailability
{
    public PersistenceAvailability(bool isAvailable, bool isDemoMode)
    {
        if (isAvailable && isDemoMode)
            throw new ArgumentException("Demo mode cannot be enabled when persistence is available.", nameof(isDemoMode));

        IsAvailable = isAvailable;
        IsDemoMode = isDemoMode;
    }

    public bool IsAvailable { get; }
    public bool IsDemoMode { get; }
    public string Notice => IsDemoMode
        ? "O Preview usa conteúdo demonstrativo somente para visualização. Nenhuma alteração é persistida."
        : "Banco não configurado neste ambiente Development. Operações persistentes estão indisponíveis.";
    public string UnavailableMessage =>
        "O banco PostgreSQL não está configurado. Configure ConnectionStrings:Portfolio no ambiente Development para habilitar operações persistentes.";

    public void EnsureAvailable()
    {
        if (!IsAvailable)
            throw new PersistenceUnavailableException(UnavailableMessage);
    }
}

public sealed class PersistenceUnavailableException(string message) : InvalidOperationException(message)
{
}
