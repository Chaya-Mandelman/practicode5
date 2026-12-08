using GitHubPortfolio.Service;
using GitHubPortfolio.Service.Models;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    // GET api/github/portfolio
    [HttpGet("portfolio")]
    public async Task<ActionResult<IReadOnlyList<RepositoryInfo>>> GetPortfolio()
    {
        return Ok(await _gitHubService.GetPortfolio());
    }

    // GET api/github/search?repositoryName=...&language=...&userName=...
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<RepositorySearchResult>>> SearchRepositories(
        [FromQuery] string? repositoryName,
        [FromQuery] string? language,
        [FromQuery] string? userName)
    {
        try
        {
            return Ok(await _gitHubService.SearchRepositories(repositoryName, language, userName));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
