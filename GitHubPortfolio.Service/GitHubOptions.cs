namespace GitHubPortfolio.Service;

// Settings for connecting to GitHub, bound from the "GitHub" configuration section.
// UserName comes from appsettings.json, Token comes from secrets.json (User Secrets).
public class GitHubOptions
{
    public const string SectionName = "GitHub";

    public string UserName { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;
}
