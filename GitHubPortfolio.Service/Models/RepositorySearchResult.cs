namespace GitHubPortfolio.Service.Models;

// One public repository returned by the search.
public class RepositorySearchResult
{
    public string Name { get; set; } = string.Empty;

    public string Owner { get; set; } = string.Empty;

    public string? Language { get; set; }

    public int Stars { get; set; }

    public string Url { get; set; } = string.Empty;
}
