namespace GitHubPortfolio.Service.Models;

// One repository in the portfolio.
public class RepositoryInfo
{
    public string Name { get; set; } = string.Empty;

    public IReadOnlyList<string> Languages { get; set; } = [];

    public DateTimeOffset? LastCommit { get; set; }

    public int Stars { get; set; }

    public int PullRequestsCount { get; set; }

    public string? HomepageUrl { get; set; }
}
