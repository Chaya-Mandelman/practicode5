using GitHubPortfolio.Service.Models;
using Microsoft.Extensions.Options;
using Octokit;

namespace GitHubPortfolio.Service;

public class GitHubService : IGitHubService
{
    private const string AppName = "practicode5";

    private readonly GitHubClient _client;        // authenticated with my token
    private readonly GitHubClient _publicClient;  // no authentication, for the general search
    private readonly string _userName;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _userName = options.Value.UserName;

        _client = new GitHubClient(new ProductHeaderValue(AppName))
        {
            Credentials = new Credentials(options.Value.Token)
        };

        _publicClient = new GitHubClient(new ProductHeaderValue(AppName));
    }

    public async Task<IReadOnlyList<RepositoryInfo>> GetPortfolio()
    {
        var repositories = await _client.Repository.GetAllForUser(_userName);
        var portfolio = new List<RepositoryInfo>();

        foreach (var repository in repositories)
        {
            var owner = repository.Owner.Login;
            var name = repository.Name;

            var languages = await _client.Repository.GetAllLanguages(owner, name);

            var pullRequests = await _client.PullRequest.GetAllForRepository(
                owner, name, new PullRequestRequest { State = ItemStateFilter.All });

            portfolio.Add(new RepositoryInfo
            {
                Name = name,
                Languages = languages.Select(l => l.Name).ToList(),
                LastCommit = await GetLastCommitDate(owner, name),
                Stars = repository.StargazersCount,
                PullRequestsCount = pullRequests.Count,
                HomepageUrl = string.IsNullOrWhiteSpace(repository.Homepage) ? null : repository.Homepage
            });
        }

        return portfolio;
    }

    public async Task<IReadOnlyList<RepositorySearchResult>> SearchRepositories(string? repositoryName, string? language, string? userName)
    {
        var request = string.IsNullOrWhiteSpace(repositoryName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repositoryName) { In = [InQualifier.Name] };

        if (!string.IsNullOrWhiteSpace(language))
        {
            if (!Enum.TryParse<Language>(language, ignoreCase: true, out var parsedLanguage))
                throw new ArgumentException($"Unknown language: {language}", nameof(language));

            request.Language = parsedLanguage;
        }

        if (!string.IsNullOrWhiteSpace(userName))
            request.User = userName;

        var result = await _publicClient.Search.SearchRepo(request);

        return result.Items.Select(r => new RepositorySearchResult
        {
            Name = r.Name,
            Owner = r.Owner.Login,
            Language = r.Language,
            Stars = r.StargazersCount,
            Url = r.HtmlUrl
        }).ToList();
    }

    // Date of the latest commit, or null when the repository has no commits yet.
    private async Task<DateTimeOffset?> GetLastCommitDate(string owner, string name)
    {
        try
        {
            var commits = await _client.Repository.Commit.GetAll(
                owner, name, new ApiOptions { PageSize = 1, PageCount = 1, StartPage = 1 });

            return commits.FirstOrDefault()?.Commit.Author.Date;
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            // GitHub returns 409 Conflict for an empty repository.
            return null;
        }
    }
}
