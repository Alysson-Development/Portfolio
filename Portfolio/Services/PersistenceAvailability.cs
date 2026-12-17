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
        ? "Preview mode uses demonstration content for display only. Changes are not saved."
        : "The database is not configured in this Development environment. Persistent operations are unavailable.";
    public string UnavailableMessage =>
        "PostgreSQL is not configured. Set ConnectionStrings:Portfolio in the Development environment to enable persistent operations.";

    public void EnsureAvailable()
    {
        if (!IsAvailable)
            throw new PersistenceUnavailableException(UnavailableMessage);
    }
}

public sealed class PersistenceUnavailableException(string message) : InvalidOperationException(message)
{
}
