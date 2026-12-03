using System;
using api.Data;
using api.DbModels;
using api.IDbServices;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices;

public class CrawlPlayerDbService : ICrawlPlayerDbService
{
    private readonly ILogger<CrawlPlayerDbService> _logger;
    private readonly AppDbContext _dbContext;
    public CrawlPlayerDbService(AppDbContext appDbContext,ILogger<CrawlPlayerDbService> logger)
    {
        _logger=logger;
        _dbContext=appDbContext;
    }
    public async Task<bool> AddListPlayersAsync(List<CrawlPlayer> crawlPlayers,CancellationToken ct)
    {
        try
        {
            await _dbContext.crawlPlayers.AddRangeAsync(crawlPlayers,ct);
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }
        catch(Exception ex)
        {
            return false;
        }

    }
    public async Task<List<CrawlPlayer>> GetPlayersAsync(CancellationToken ct)
    {
        var players = await _dbContext.crawlPlayers.ToListAsync(ct);
        return players;
    }
    public async Task<List<CrawlPlayer>> GetActivePlayersToInsertMatchesAsync(string platform, int take, CancellationToken ct) =>
    await _dbContext.crawlPlayers
        .Where(p => p.Platform == platform)
        .Where(p => p.LastCrawledAt == null || p.LastCrawledAt < DateTime.UtcNow.AddHours(-6))
        .OrderBy(p => p.LastCrawledAt)
        .Take(take)
        .ToListAsync(ct);

    public async Task<int> CountPlayersAsync(CancellationToken ct) =>
        await _dbContext.crawlPlayers.CountAsync(ct);

    public async Task<int> RegisterCrawlResultsAsync(Dictionary<string, bool> hadNewMatches, int maxEmptyCrawls, CancellationToken ct)
    {
        if (hadNewMatches.Count == 0) return 0;

        var puuids = hadNewMatches.Keys.ToList();
        var players = await _dbContext.crawlPlayers.Where(p => puuids.Contains(p.Puuid)).ToListAsync(ct);
        var now = DateTime.UtcNow;
        var removed = 0;

        foreach (var player in players)
        {
            player.LastCrawledAt = now;
            player.EmptyCrawls = hadNewMatches[player.Puuid] ? 0 : player.EmptyCrawls + 1;
            if (player.EmptyCrawls >= maxEmptyCrawls)
            {
                _dbContext.crawlPlayers.Remove(player);
                removed++;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return removed;
    }
    public async Task<List<string>> GetExistingPuuidListAsync(List<string> puuids,CancellationToken ct)
    {
        var puuidsSelected = await _dbContext.crawlPlayers.Where(p=>puuids.Contains(p.Puuid)).Select(p=>p.Puuid).ToListAsync(ct);
        return puuidsSelected;
    }
    public async Task<CrawlPlayer?> IsPlayerExistByPuuidAsync(string puuid,CancellationToken ct)
    {
        var player = await _dbContext.crawlPlayers.FirstOrDefaultAsync(p=>p.Puuid==puuid,ct);
        return player;
    }
    
    public async Task<bool> SetCrawlTimeByPuuidAsync(string puuid, CancellationToken ct)
    {
        var player = await _dbContext.crawlPlayers.FirstOrDefaultAsync(p => p.Puuid == puuid, ct);
        if (player == null) return false;

        player.LastCrawledAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<int> HowManyPlayersWhoDoesntCrowledOrCrowledLogTimeAgoAsync(CancellationToken ct) =>
        await _dbContext.crawlPlayers
        .CountAsync(p => p.LastCrawledAt == null || p.LastCrawledAt < DateTime.UtcNow.AddHours(-6), ct);
    public async Task<bool> AddPlayerAsync(CrawlPlayer crawlPlayer,CancellationToken ct)
    {
        try
        {
            await _dbContext.crawlPlayers.AddAsync(crawlPlayer,ct);
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }
        catch(Exception ex)
        {
            return false;
        }

    }
    
}
