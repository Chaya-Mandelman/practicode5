using GitHubPortfolio.Service.Models;
using Microsoft.Extensions.Options;
using Octokit;
using Octokit.Internal;
using System.Reflection;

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
        // GitHub does not allow an empty search.
        if (string.IsNullOrWhiteSpace(repositoryName) && string.IsNullOrWhiteSpace(language) && string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("At least one search parameter must be provided (repositoryName, language or userName).");

        var request = string.IsNullOrWhiteSpace(repositoryName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repositoryName) { In = [InQualifier.Name] };

        if (!string.IsNullOrWhiteSpace(language))
        {
            request.Language = ParseLanguage(language);
        }

        if (!string.IsNullOrWhiteSpace(userName))
            request.User = userName;

        SearchRepositoryResult result;
        try
        {
            result = await _publicClient.Search.SearchRepo(request);
        }
        catch (ApiValidationException)
        {
            // GitHub returns 422 Validation Failed when the user does not exist: no repositories match.
            return [];
        }

        return result.Items.Select(r => new RepositorySearchResult
        {
            Name = r.Name,
            Owner = r.Owner.Login,
            Language = r.Language,
            Stars = r.StargazersCount,
            Url = r.HtmlUrl
        }).ToList();
    }

    // GitHub names that are different from the Octokit names.
    private static readonly Dictionary<string, Language> LanguageAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["C#"] = Language.CSharp,
        ["C++"] = Language.CPlusPlus,
        ["F#"] = Language.FSharp
    };

    // Finds the Octokit language by its GitHub name (C#), its enum name (CSharp) or its Octokit parameter (cpp).
    private static Language ParseLanguage(string language)
    {
        if (LanguageAliases.TryGetValue(language, out var alias))
            return alias;

        foreach (var value in Enum.GetValues<Language>())
        {
            var gitHubName = typeof(Language).GetField(value.ToString())!
                .GetCustomAttribute<ParameterAttribute>()?.Value;

            if (string.Equals(value.ToString(), language, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(gitHubName, language, StringComparison.OrdinalIgnoreCase))
                return value;
        }

        throw new ArgumentException($"Unknown language: {language}", nameof(language));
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
