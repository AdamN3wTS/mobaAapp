using api.Client;
using api.Crawler;
using api.Data;
using api.IServices;
using api.Services;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using api.IDbServices;
using api.DbServices;
using api.Stats;
using api.DatabaseCleaner;

DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);
var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
if (connectionString == null)
{
    throw new NullReferenceException("ConnectionString==null");
}
builder.Services.AddDbContext<AppDbContext>(o=>o.UseNpgsql(connectionString));

builder.Services.AddControllers();
builder.Services.AddScoped<IAccountInfoService,AccountInfoService>();
builder.Services.AddScoped<ICrawlerService,CrawlerService>();
builder.Services.AddScoped<ICrawlPlayerDbService,CrawlPlayerDbService>();
builder.Services.AddScoped<IKnownPlayerDbService,KnownPlayerDbService>();
builder.Services.AddScoped<IMatchDbService,MatchDbService>();
builder.Services.AddScoped<IPlayerService,PlayerService>();
builder.Services.AddScoped<IChampionService,ChampionService>();
builder.Services.AddScoped<IDbCleanerService,DbCleanerService>();


builder.Services.AddScoped<IStatsService,StatsService>();
builder.Services.AddScoped<IMatchService,MatchService>();

builder.Services.AddSingleton<RiotRateLimiter>();


builder.Services.AddHttpClient<IRiotClient,RiotClient>();
var allowedOrigins = (Environment.GetEnvironmentVariable("FRONTEND_ORIGIN") ?? "")
    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(o => o.TrimEnd('/'))
    .Where(o => o.Length > 0)
    .ToArray();
if (allowedOrigins.Length == 0)
{
    allowedOrigins = new[] { "http://localhost:3000" };
}
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddHostedService<DatabaseCleaner>();

if (Environment.GetEnvironmentVariable("CRAWLER_ENABLED") == "true")
{
    builder.Services.AddHostedService<Crawler>();
    builder.Services.AddHostedService<StatsBcg>();
}

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<IMatchDbService>().BackfillKnownPlayersAsync(CancellationToken.None);
}
app.UseCors();
app.MapControllers();
app.Run();
