using System.Globalization;
using api.Client;
using api.Helpers;
using api.IDbServices;
using api.IServices;

namespace api.Crawler;

public class Crawler : BackgroundService
{
    private readonly ILogger<Crawler> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public Crawler(IServiceScopeFactory scopeFactory, ILogger<Crawler> logger)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    private static int EnvInt(string name, int fallback) =>
        int.TryParse(Environment.GetEnvironmentVariable(name), out var v) ? v : fallback;

    private static double EnvDouble(string name, double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    public static int TargetMatches(int limit, double tauDays, double daysSincePatchStart) =>
        (int)(limit * (1 - Math.Exp(-Math.Max(daysSincePatchStart, 0) / tauDays)));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Crawler starting...");
        var delay = TimeSpan.FromMinutes(EnvInt("CRAWL_TIME_MINUTES", 10));
        var limit = EnvInt("MATCH_LIMIT", 75000);
        var tauDays = EnvDouble("CRAWL_CURVE_DAYS", 2.5);
        var maxPerRun = EnvInt("CRAWL_MAX_PER_RUN", 300);
        var maxPlayers = EnvInt("MAX_CRAWL_PLAYERS", 5000);

        await Task.Yield();
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var crawlerService = scope.ServiceProvider.GetRequiredService<ICrawlerService>();
                    var playerDb = scope.ServiceProvider.GetRequiredService<ICrawlPlayerDbService>();
                    var matchDb = scope.ServiceProvider.GetRequiredService<IMatchDbService>();
                    var riotClient = scope.ServiceProvider.GetRequiredService<IRiotClient>();

                    var latestPatch = await GetLatestPatchAsync(riotClient, matchDb, stoppingToken);
                    var count = latestPatch == null ? 0 : await matchDb.CountCrawledInPatchAsync(latestPatch, stoppingToken);
                    var patchStart = latestPatch == null ? null : await matchDb.GetPatchStartAsync(latestPatch, stoppingToken);
                    var days = patchStart == null ? 0 : (DateTime.UtcNow - patchStart.Value).TotalDays;

                    var target = Math.Min(limit, Math.Max(TargetMatches(limit, tauDays, days), maxPerRun));
                    var deficit = target - count;

                    _logger.LogInformation(
                        "Patch {Patch}, dzień {Days:F1}: {Count}/{Target} meczów (limit {Limit}), brakuje {Deficit}",
                        latestPatch, days, count, target, limit, Math.Max(deficit, 0));

                    if (deficit > 0)
                    {
                        var quota = Math.Min(deficit, maxPerRun);
                        var playersToTake = Math.Clamp(quota / 10, 3, 30);

                        var totalPlayers = await playerDb.CountPlayersAsync(stoppingToken);
                        var duePlayers = await playerDb.HowManyPlayersWhoDoesntCrowledOrCrowledLogTimeAgoAsync(stoppingToken);
                        var poolLow = duePlayers < playersToTake * 2 && totalPlayers < maxPlayers;

                        if (poolLow && duePlayers < playersToTake)
                        {
                            var rank = RandomRankGenerator.GenerateRandomRank();
                            await crawlerService.GetPlayerList("eun1", rank.Tier, "RANKED_SOLO_5x5", rank.Division, Random.Shared.Next(1, 11), stoppingToken);
                        }

                        _logger.LogInformation(
                            "Gracze: {Total}/{Max}, do odpytania: {Due}; biorę {Take} graczy, maks. {Quota} meczów, szukanie nowych: {Discover}",
                            totalPlayers, maxPlayers, duePlayers, playersToTake, quota, poolLow);

                        await crawlerService.InsertMatches(latestPatch, quota, playersToTake, poolLow, stoppingToken);
                    }
                }

                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd crawlera");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }

    private static async Task<string?> GetLatestPatchAsync(IRiotClient riotClient, IMatchDbService matchDb, CancellationToken ct)
    {
        string? riotPatch = await riotClient.GetCurrentVersionAsync();
        string? dbPatch = (await matchDb.GetLatestMatch(ct))?.Patch;
        return new[] { riotPatch, dbPatch }
            .Where(p => p != null)
            .Select(p => Version.Parse(p!))
            .Max()
            ?.ToString(2);
    }
}
