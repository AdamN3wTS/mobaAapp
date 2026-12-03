using System;
using api.Client;
using api.DbModels;
using api.Helpers;
using api.IDbServices;
using api.IServices;
using api.Models;
using Api.DTOs;

namespace api.Services;

public class PlayerService : IPlayerService
{
    private readonly IRiotClient _riotClient;
    private readonly IMatchDbService _matchDb;
    private readonly ILogger<PlayerService> _logger;
    public PlayerService(IRiotClient riotClient, IMatchDbService matchDb, ILogger<PlayerService> logger)
    {
        _riotClient=riotClient;
        _matchDb=matchDb;
        _logger=logger;
    }

    public async Task<ResponseDto<PlayerProfileDTO?>> GetProfileAsync(string gameName, string tagLine)
    {
        var playerRiot = await _riotClient.GetAccountByRiotIdAsync(gameName,tagLine);
        if (playerRiot.StatusCode != System.Net.HttpStatusCode.OK)
        {
            return new ResponseDto<PlayerProfileDTO?>(){Data=null,Message="Not Found",StatusCode=playerRiot.StatusCode,IsSuccess=false};
        }
        var summoner = await _riotClient.GetSummonerByPuuidAsync("eun1",playerRiot.Data.Puuid);
        if (summoner.StatusCode != System.Net.HttpStatusCode.OK)
        {
            return new ResponseDto<PlayerProfileDTO?>(){Data=null,Message="Not Found",StatusCode=summoner.StatusCode,IsSuccess=false};
        }
        var ranks = await _riotClient.GetRanksByPuuidAsync("eun1",summoner.Data.Puuid);
        if (ranks.StatusCode != System.Net.HttpStatusCode.OK)
        {
            return new ResponseDto<PlayerProfileDTO?>(){Data=null,Message="Not Found",StatusCode=ranks.StatusCode,IsSuccess=false};
        }
        var ranksDto = ranks.Data.Select(p=> new RankedInfoDTO{LeaguePoints=p.LeaguePoints,HotStreak=p.HotStreak,Wins=p.Wins,Losses=p.Losses,Rank=p.Rank,Tier=p.Tier,QueueType=p.QueueType}).ToList();
        
        var dto = new PlayerProfileDTO()
        {
            Puuid=summoner.Data.Puuid,
            ProfileIconId=summoner.Data.ProfileIconId,
            SummonerLevel=summoner.Data.SummonerLevel,
            GameName=gameName,
            TagLine=tagLine,
            Ranks=ranksDto
        };
        return new ResponseDto<PlayerProfileDTO?>(){Message="success",IsSuccess=true,StatusCode=System.Net.HttpStatusCode.OK,Data=dto};
        
    }
    public async Task<ResponseDto<PaginatedMatchHistoryDTO?>> GetMatchHistoryAsync(string puuid, int page, int pageSize)
    {
        int skip = (page - 1) * pageSize;

        if (skip >= 100)
        {
            return new ResponseDto<PaginatedMatchHistoryDTO?>
            {
                IsSuccess = true,
                StatusCode = System.Net.HttpStatusCode.OK,
                Message = "success",
                Data = new PaginatedMatchHistoryDTO { Page = page, PageSize = pageSize, TotalItems = 0, Matches = new List<MatchSummaryDTO>() }
            };
        }

        int count = Math.Min(skip + pageSize, 100);

        var idsResponse = await _riotClient.GetRecentMatchIdsAsync("europe", puuid, count);
        if (idsResponse.StatusCode != System.Net.HttpStatusCode.OK || idsResponse.Data == null)
        {
            return new ResponseDto<PaginatedMatchHistoryDTO?>() { Data = null, Message = "Not Found", StatusCode = idsResponse.StatusCode, IsSuccess = false };
        }

        var pageIds = idsResponse.Data.Skip(skip).Take(pageSize).ToList();

        var ct = CancellationToken.None;
        var fromDb = await _matchDb.GetMatchesWithParticipantsAsync(pageIds, ct);
        var known = fromDb.Select(m => m.MatchId).ToHashSet();
        var missing = pageIds.Where(id => !known.Contains(id)).ToList();

        var fetched = await Task.WhenAll(missing.Select(id => _riotClient.GetMatchAsync(id)));
        var fresh = fetched
            .Where(r => r.StatusCode == System.Net.HttpStatusCode.OK && r.Data != null)
            .Select(r => MatchMapper.ToEntity(r.Data!, isCrawled: false))
            .ToList();

        foreach (var m in fresh)
        {
            try { await _matchDb.TrySaveMatchAsync(m, ct); }
            catch (Exception ex) { _logger.LogWarning(ex, "Nie udało się zapisać meczu {MatchId} z historii", m.MatchId); }
        }

        var matches = fromDb.Concat(fresh)
            .Select(m => ToSummary(m, puuid))
            .Where(x => x != null)
            .Select(x => x!)
            .OrderByDescending(x => x.GameCreationTimestamp)
            .ToList();

        if (missing.Count > 0 && fresh.Count < missing.Count)
            _logger.LogWarning("Historia {Puuid}: nie udało się pobrać {Failed}/{Missing} meczów z Riota", puuid, missing.Count - fresh.Count, missing.Count);

        var dto = new PaginatedMatchHistoryDTO
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = idsResponse.Data.Count, 
            Matches = matches
        };

        return new ResponseDto<PaginatedMatchHistoryDTO?>() { Message = "success", IsSuccess = true, StatusCode = System.Net.HttpStatusCode.OK, Data = dto };
    }

    private const int SearchMinLength = 2;
    private const int SearchTake = 8;

    public async Task<ResponseDto<List<PlayerSearchHitDTO>?>> SearchPlayersAsync(string query, CancellationToken ct)
    {
        var q = (query ?? "").Trim();
        var parts = q.Split('#', 2);
        var name = parts[0].Trim();
        var tag = parts.Length > 1 ? parts[1].Trim() : null;

        if (name.Length < SearchMinLength)
            return new ResponseDto<List<PlayerSearchHitDTO>?> { IsSuccess = true, StatusCode = System.Net.HttpStatusCode.OK, Data = new() };

        var hits = await _matchDb.SearchPlayersAsync(name, tag, SearchTake, ct);
        return new ResponseDto<List<PlayerSearchHitDTO>?> { IsSuccess = true, StatusCode = System.Net.HttpStatusCode.OK, Message = "success", Data = hits };
    }

    private static MatchSummaryDTO? ToSummary(Match m, string puuid)
    {
        var p = m.Participants.FirstOrDefault(x => x.Puuid == puuid);
        if (p == null) return null;

        return new MatchSummaryDTO
        {
            MatchId = m.MatchId,
            IsWin = p.IsWin,
            GameDurationInSeconds = m.DurationSeconds,
            QueueType = MapQueue(m.QueueId),
            Patch = m.Patch,
            LpChange = 0,
            GameCreationTimestamp = new DateTimeOffset(DateTime.SpecifyKind(m.PlayedAt, DateTimeKind.Utc)),
            ChampionName = p.ChampionName,
            ChampionId = p.ChampionId,
            Stats = new MatchPlayerStatsDTO
            {
                Kills = p.Kills,
                Deaths = p.Deaths,
                Assists = p.Assists,
                TotalMinionsKilled = p.Cs,
            },
            Participants = m.Participants
                .OrderBy(x => x.ParticipantNumber)
                .Select(x => new MatchParticipantSummaryDTO
                {
                    IsCurrentPlayer = x.Puuid == puuid,
                    GameName = x.GameName,
                    TagLine = x.TagLine,
                    ChampionId = x.ChampionId,
                    ChampionName = x.ChampionName,
                    TeamPosition = x.TeamPosition,
                    TeamId = x.TeamId,
                    IsWin = x.IsWin,
                    Kills = x.Kills,
                    Deaths = x.Deaths,
                    Assists = x.Assists,
                    Summoner1Id = x.Spell1Id,
                    Summoner2Id = x.Spell2Id,
                    Items = x.ItemIds.Select(itemId => new MatchItemDTO { ItemId = itemId }).ToList()
                })
                .ToList()
        };
    }

    private static string MapQueue(int queueId) => queueId switch
    {
        420 => "Ranked Solo",
        440 => "Ranked Flex",
        400 => "Normal Draft",
        430 => "Normal Blind",
        450 => "ARAM",
        490 => "Quickplay",
        1700 => "Arena",
        _ => "Other"
    };
}
