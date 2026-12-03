using System;
using api.Client;
using api.Data;
using api.DbModels;
using api.IDbServices;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api.DbServices;

public class MatchDbService : IMatchDbService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<MatchDbService> _logger;
    public MatchDbService(AppDbContext appDbContext,ILogger<MatchDbService> logger)
    {
        _logger=logger;
        _dbContext=appDbContext;
    }
    public async Task<bool> IsMatchExistByMatchIdAsync(string matchId,CancellationToken ct)
    {
        var match= await _dbContext.matches.FirstOrDefaultAsync(p=>p.MatchId==matchId,ct);
        return match==null ? false :true;
    }
    public async Task<HashSet<string>> GetExistingMatchIdsAsync(List<string> ids, CancellationToken ct) =>
    (await _dbContext.matches
        .Where(m => ids.Contains(m.MatchId))
        .Select(m => m.MatchId)
        .ToListAsync(ct))
    .ToHashSet();
    public async Task<bool> AddMatchAsync(Match match, CancellationToken ct)
    {
        
        await _dbContext.matches.AddAsync(match,ct);            
        await _dbContext.SaveChangesAsync(ct);    
        await UpsertKnownPlayersAsync(match, ct);
        return true;
        
        
    }
    public async Task DeleteMatchesBeforePatchAsync(string patch, CancellationToken ct)
    {
        var toDelete = await _dbContext.matches.CountAsync(m => m.Patch != patch, ct);
        _logger.LogInformation("Patch do zachowania: {Patch}, meczów do usunięcia: {Count}", patch, toDelete);

        _dbContext.Database.SetCommandTimeout(TimeSpan.FromMinutes(5));

        var total = 0;
        try
        {
            while (true)
            {
                var ids = await _dbContext.matches
                    .Where(m => m.Patch != patch)
                    .Select(m => m.MatchId)
                    .Take(500)
                    .ToListAsync(ct);

                if (ids.Count == 0) break;

                total += await _dbContext.matches
                    .Where(m => ids.Contains(m.MatchId))
                    .ExecuteDeleteAsync(ct);

                _logger.LogInformation("Usunięto {Total}/{All}", total, toDelete);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Błąd przy usuwaniu meczów (usunięto {Total})", total);
            throw;
        }

    }
    public async Task<Match?> GetLatestMatch(CancellationToken ct)
    {
        var match = await _dbContext.matches.Where(p=>p.IsCrawled).OrderByDescending(p=>p.PlayedAt).FirstOrDefaultAsync(ct);
        return match;
    }
    public async Task<long> GetFirstMatchInCurrnetPatch(string riotPatch)
    {
        string? dbPatch = (await GetLatestMatch(new CancellationToken()))?.Patch;
        var latestPatch = new[] { riotPatch, dbPatch }.Where(p => p != null)
            .Select(p => Version.Parse(p!))
            .Max()
            ?.ToString(2);  
        if (latestPatch == null)  return new DateTimeOffset(DateTime.UtcNow.AddDays(-2)).ToUnixTimeSeconds();
        var match = await _dbContext.matches.Where(p=>p.IsCrawled && p.Patch==latestPatch).OrderBy(p=>p.PlayedAt).FirstOrDefaultAsync();
        if (match == null)
        {
            return new DateTimeOffset(DateTime.UtcNow.AddDays(-2)).ToUnixTimeSeconds();
        }
        return new DateTimeOffset(match.PlayedAt).ToUnixTimeSeconds();
    }

    public async Task<Match?> GetMatchWithDetailsAsync(string matchId, CancellationToken ct) =>
        await _dbContext.matches
            .AsNoTracking()
            .Include(m => m.Participants).ThenInclude(p => p.Frames)
            .Include(m => m.Participants).ThenInclude(p => p.ItemPurchases)
            .Include(m => m.Teams)
            .Include(m => m.ObjectiveEvents)
            .Include(m => m.KillEvents)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.MatchId == matchId, ct);

    public async Task<bool> TrySaveMatchAsync(Match match, CancellationToken ct)
    {
        try
        {
            await _dbContext.matches.AddAsync(match, ct);
            await _dbContext.SaveChangesAsync(ct);
            await UpsertKnownPlayersAsync(match, ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _dbContext.ChangeTracker.Clear();
            return false;
        }
    }

    public async Task<List<Match>> GetMatchesWithParticipantsAsync(List<string> matchIds, CancellationToken ct) =>
        await _dbContext.matches
            .AsNoTracking()
            .Where(m => matchIds.Contains(m.MatchId))
            .Include(m => m.Participants)
            .ToListAsync(ct);

    public async Task<List<Api.DTOs.PlayerSearchHitDTO>> SearchPlayersAsync(string namePrefix, string? tagPrefix, int take, CancellationToken ct)
    {
        var name = namePrefix.ToLowerInvariant();
        var query = _dbContext.knownPlayers.AsNoTracking().Where(p => p.NameLower.StartsWith(name));
        if (!string.IsNullOrEmpty(tagPrefix))
        {
            var tag = tagPrefix.ToLowerInvariant();
            query = query.Where(p => p.TagLower.StartsWith(tag));
        }

        return await query
            .OrderByDescending(p => p.Games)
            .ThenByDescending(p => p.LastPlayedAt)
            .Take(take)
            .Select(p => new Api.DTOs.PlayerSearchHitDTO
            {
                Puuid = p.Puuid,
                GameName = p.GameName,
                TagLine = p.TagLine,
                ChampionId = p.ChampionId,
                ChampionName = p.ChampionName,
                Games = p.Games
            })
            .ToListAsync(ct);
    }

    public async Task BackfillKnownPlayersAsync(CancellationToken ct)
    {
        if (await _dbContext.knownPlayers.AnyAsync(ct)) return;
        if (!await _dbContext.matchParticipants.AnyAsync(ct)) return;

        _logger.LogInformation("knownPlayers jest puste - wypełniam z istniejących meczów...");
        _dbContext.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        var inserted = await _dbContext.Database.ExecuteSqlRawAsync(@"
INSERT INTO ""knownPlayers"" (""Puuid"",""GameName"",""TagLine"",""NameLower"",""TagLower"",""ChampionId"",""ChampionName"",""Games"",""LastPlayedAt"")
SELECT DISTINCT ON (p.""Puuid"")
       p.""Puuid"", p.""GameName"", COALESCE(p.""TagLine"", ''), lower(p.""GameName""), lower(COALESCE(p.""TagLine"", '')),
       p.""ChampionId"", COALESCE(p.""ChampionName"", ''), count(*) OVER (PARTITION BY p.""Puuid"")::int, m.""PlayedAt""
FROM ""matchParticipants"" p
JOIN matches m ON m.""MatchId"" = p.""MatchId""
WHERE p.""Puuid"" IS NOT NULL AND p.""Puuid"" <> '' AND p.""GameName"" IS NOT NULL AND p.""GameName"" <> ''
ORDER BY p.""Puuid"", m.""PlayedAt"" DESC
ON CONFLICT (""Puuid"") DO NOTHING;", ct);

        _dbContext.Database.SetCommandTimeout(null);
        _logger.LogInformation("knownPlayers: dodano {Count} graczy w {Seconds:F1}s", inserted, sw.Elapsed.TotalSeconds);
    }

    private async Task UpsertKnownPlayersAsync(Match match, CancellationToken ct)
    {
        var players = match.Participants
            .Where(p => !string.IsNullOrEmpty(p.Puuid) && !string.IsNullOrEmpty(p.GameName))
            .GroupBy(p => p.Puuid)
            .Select(g => g.First())
            .ToList();
        if (players.Count == 0) return;

        var values = new List<string>();
        var parameters = new List<object>();
        foreach (var p in players)
        {
            var i = parameters.Count;
            values.Add($"({{{i}}},{{{i + 1}}},{{{i + 2}}},{{{i + 3}}},{{{i + 4}}},{{{i + 5}}},{{{i + 6}}},1,{{{i + 7}}})");
            parameters.AddRange(new object[]
            {
                p.Puuid, p.GameName, p.TagLine ?? "", p.GameName.ToLowerInvariant(), (p.TagLine ?? "").ToLowerInvariant(),
                p.ChampionId, p.ChampionName ?? "", DateTime.SpecifyKind(match.PlayedAt, DateTimeKind.Utc)
            });
        }

        var sql = $@"
INSERT INTO ""knownPlayers"" (""Puuid"",""GameName"",""TagLine"",""NameLower"",""TagLower"",""ChampionId"",""ChampionName"",""Games"",""LastPlayedAt"")
VALUES {string.Join(",", values)}
ON CONFLICT (""Puuid"") DO UPDATE SET
  ""Games"" = ""knownPlayers"".""Games"" + 1,
  ""GameName"" = CASE WHEN EXCLUDED.""LastPlayedAt"" >= ""knownPlayers"".""LastPlayedAt"" THEN EXCLUDED.""GameName"" ELSE ""knownPlayers"".""GameName"" END,
  ""TagLine"" = CASE WHEN EXCLUDED.""LastPlayedAt"" >= ""knownPlayers"".""LastPlayedAt"" THEN EXCLUDED.""TagLine"" ELSE ""knownPlayers"".""TagLine"" END,
  ""NameLower"" = CASE WHEN EXCLUDED.""LastPlayedAt"" >= ""knownPlayers"".""LastPlayedAt"" THEN EXCLUDED.""NameLower"" ELSE ""knownPlayers"".""NameLower"" END,
  ""TagLower"" = CASE WHEN EXCLUDED.""LastPlayedAt"" >= ""knownPlayers"".""LastPlayedAt"" THEN EXCLUDED.""TagLower"" ELSE ""knownPlayers"".""TagLower"" END,
  ""ChampionId"" = CASE WHEN EXCLUDED.""LastPlayedAt"" >= ""knownPlayers"".""LastPlayedAt"" THEN EXCLUDED.""ChampionId"" ELSE ""knownPlayers"".""ChampionId"" END,
  ""ChampionName"" = CASE WHEN EXCLUDED.""LastPlayedAt"" >= ""knownPlayers"".""LastPlayedAt"" THEN EXCLUDED.""ChampionName"" ELSE ""knownPlayers"".""ChampionName"" END,
  ""LastPlayedAt"" = GREATEST(EXCLUDED.""LastPlayedAt"", ""knownPlayers"".""LastPlayedAt"");";

        try
        {
            await _dbContext.Database.ExecuteSqlRawAsync(sql, parameters, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Nie udało się zaktualizować knownPlayers dla meczu {MatchId}", match.MatchId);
        }
    }

    public async Task AttachTimelineAsync(string matchId, api.Models.Timeline.TimelineDto timeline, CancellationToken ct)
    {
        var match = await _dbContext.matches
            .Include(m => m.Participants)
            .Include(m => m.Teams)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.MatchId == matchId, ct);
        if (match == null || match.HasTimeline) return;

        api.Helpers.TimelineMapper.Apply(match, timeline);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task ReplaceMatchAsync(Match match, CancellationToken ct)
    {
        await using var tx = await _dbContext.Database.BeginTransactionAsync(ct);
        await _dbContext.matches.Where(m => m.MatchId == match.MatchId).ExecuteDeleteAsync(ct);
        await _dbContext.matches.AddAsync(match, ct);
        await _dbContext.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }

    public async Task<int> CountCrawledInPatchAsync(string patch, CancellationToken ct) =>
        await _dbContext.matches.CountAsync(m => m.IsCrawled && m.Patch == patch, ct);

    public async Task<DateTime?> GetPatchStartAsync(string patch, CancellationToken ct) =>
        await _dbContext.matches
            .Where(m => m.IsCrawled && m.Patch == patch)
            .MinAsync(m => (DateTime?)m.PlayedAt, ct);

    public async Task<int> GetMatchesCountAsync(CancellationToken ct)
    {
        var matchesCount = await _dbContext.matches.CountAsync(ct);
        return matchesCount;
    }
}
