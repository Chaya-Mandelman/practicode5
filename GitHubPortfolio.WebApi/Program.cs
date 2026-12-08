using GitHubPortfolio.Service;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// GitHub settings: UserName from appsettings.json, Token from secrets.json.
builder.Services.Configure<GitHubOptions>(builder.Configuration.GetSection(GitHubOptions.SectionName));

builder.Services.AddMemoryCache();

// Decorator: IGitHubService is CachedGitHubService, which wraps the real GitHubService.
builder.Services.AddSingleton<GitHubService>();
builder.Services.AddSingleton<IGitHubService>(sp =>
    new CachedGitHubService(
        sp.GetRequiredService<GitHubService>(),
        sp.GetRequiredService<IMemoryCache>()));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
