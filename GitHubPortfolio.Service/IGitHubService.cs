using GitHubPortfolio.Service.Models;

namespace GitHubPortfolio.Service;

public interface IGitHubService
{
    // Returns my repositories with languages, last commit, stars, pull requests and homepage.
    Task<IReadOnlyList<RepositoryInfo>> GetPortfolio();

    // Searches all public repositories on GitHub. Every parameter is optional.
    Task<IReadOnlyList<RepositorySearchResult>> SearchRepositories(string? repositoryName, string? language, string? userName);
}
