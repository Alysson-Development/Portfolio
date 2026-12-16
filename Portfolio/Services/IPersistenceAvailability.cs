namespace Portfolio.Services;

public interface IPersistenceAvailability
{
    bool IsAvailable { get; }
    bool IsDemoMode { get; }
    string Notice { get; }
    string UnavailableMessage { get; }
    void EnsureAvailable();
}
