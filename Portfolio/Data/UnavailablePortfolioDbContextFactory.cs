using Microsoft.EntityFrameworkCore;
using Portfolio.Services;

namespace Portfolio.Data;

public sealed class UnavailablePortfolioDbContextFactory(IPersistenceAvailability persistence) : IDbContextFactory<PortfolioDbContext>
{
    public PortfolioDbContext CreateDbContext()
    {
        persistence.EnsureAvailable();
        throw new InvalidOperationException("The unavailable context factory cannot create a database context.");
    }

    public Task<PortfolioDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        persistence.EnsureAvailable();
        throw new InvalidOperationException("The unavailable context factory cannot create a database context.");
    }
}
