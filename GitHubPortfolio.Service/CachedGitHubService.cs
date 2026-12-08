using GitHubPortfolio.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace GitHubPortfolio.Service;

// Decorator: wraps the real GitHubService and keeps GetPortfolio in an in-memory cache.
public class CachedGitHubService : IGitHubService
{
    private const string PortfolioCacheKey = "portfolio";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IReadOnlyList<RepositoryInfo>> GetPortfolio()
    {
        if (_cache.TryGetValue(PortfolioCacheKey, out IReadOnlyList<RepositoryInfo>? portfolio) && portfolio is not null)
            return portfolio;

        portfolio = await _inner.GetPortfolio();

        // The entry is removed after 5 minutes, so the next call loads fresh data from GitHub.
        _cache.Set(PortfolioCacheKey, portfolio, CacheDuration);

        return portfolio;
    }

    public Task<IReadOnlyList<RepositorySearchResult>> SearchRepositories(string? repositoryName, string? language, string? userName)
        => _inner.SearchRepositories(repositoryName, language, userName);
}
