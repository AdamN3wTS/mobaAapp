using System.Collections.Concurrent;
using System.Net;
using api.Client;
using api.DbModels;
using api.Helpers;
using api.IDbServices;
using api.IServices;
using api.Models;
using Api.DTOs;

namespace api.Services;

public class MatchService : IMatchService
{
    private readonly IMatchDbService _matchDb;
    private readonly IRiotClient _riotClient;
    private readonly ILogger<MatchService> _logger;

    public MatchService(IMatchDbService matchDb, IRiotClient riotClient, ILogger<MatchService> logger)
    {
        _matchDb = matchDb;
        _riotClient = riotClient;
        _logger = logger;
    }

    public async Task<ResponseDto<LaneComparisonDto?>> GetLaneComparisonAsync(string matchId, string puuid, CancellationToken ct)
    {
        var (match, status) = await LoadMatchAsync(matchId, ct);
        if (match == null) return Fail<LaneComparisonDto>(status, "Mecz nie został znaleziony");

        var player = match.Participants.FirstOrDefault(p => p.Puuid == puuid);
        if (player == null) return Fail<LaneComparisonDto>(HttpStatusCode.NotFound, "Gracz nie występuje w tym meczu");

        var opponent = string.IsNullOrEmpty(player.TeamPosition)
            ? null
            : match.Participants.FirstOrDefault(p => p.TeamPosition == player.TeamPosition && p.TeamId != player.TeamId);

        var minutes = Math.Max(match.DurationSeconds / 60.0, 1);
        return Ok(new LaneComparisonDto
        {
            Player = ToLanePlayer(player, minutes),
            Opponent = opponent == null ? null : ToLanePlayer(opponent, minutes)
        });
    }

    public async Task<ResponseDto<List<TeamStatsDto>?>> GetTeamStatsAsync(string matchId, CancellationToken ct)
    {
        var (match, status) = await LoadMatchAsync(matchId, ct);
        if (match == null) return Fail<List<TeamStatsDto>>(status, "Mecz nie został znaleziony");

        var teams = match.Participants
            .GroupBy(p => p.TeamId)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var t = match.Teams.FirstOrDefault(x => x.TeamId == g.Key);
                int kills = g.Sum(p => p.Kills), deaths = g.Sum(p => p.Deaths), assists = g.Sum(p => p.Assists);
                return new TeamStatsDto
                {
                    TeamId = g.Key,
                    IsWin = t?.IsWin ?? g.First().IsWin,
                    Gold = g.Sum(p => p.GoldEarned),
                    Damage = g.Sum(p => p.TotalDamageDealtToChampions),
                    Kills = kills,
                    Deaths = deaths,
                    Assists = assists,
                    Kda = Kda(kills, deaths, assists),
                    VisionScore = g.Sum(p => p.VisionScore),
                    Dragons = t?.Dragons ?? 0,
                    Barons = t?.Barons ?? 0,
                    Heralds = t?.Heralds ?? 0,
                    Grubs = t?.Grubs ?? 0,
                    Atakhans = t?.Atakhans ?? 0,
                    Towers = t?.Towers ?? 0,
                    Inhibitors = t?.Inhibitors ?? 0,
                    FirstBlood = t?.FirstBlood ?? false,
                    FirstTower = t?.FirstTower ?? false,
                    FirstDragon = t?.FirstDragon ?? false,
                    FirstBaron = t?.FirstBaron ?? false,
                    TeamfightsWon = t?.TeamfightsWon
                };
            })
            .ToList();

        return Ok(teams);
    }

    public async Task<ResponseDto<MatchTimelineDto?>> GetTimelineAsync(string matchId, CancellationToken ct)
    {
        var (match, status) = await LoadMatchAsync(matchId, ct);
        if (match == null) return Fail<MatchTimelineDto>(status, "Mecz nie został znaleziony");

        var dto = new MatchTimelineDto { HasTimeline = match.HasTimeline, DurationSeconds = match.DurationSeconds };
        if (!match.HasTimeline) return Ok(dto);

        dto.GoldDiff = match.Participants
            .SelectMany(p => p.Frames.Select(f => (p.TeamId, f.Minute, f.TotalGold)))
            .GroupBy(x => x.Minute)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var blue = g.Where(x => x.TeamId == 100).Sum(x => x.TotalGold);
                var red = g.Where(x => x.TeamId == 200).Sum(x => x.TotalGold);
                return new GoldDiffPointDto { Minute = g.Key, BlueGold = blue, RedGold = red, Diff = blue - red };
            })
            .ToList();

        dto.Objectives = match.ObjectiveEvents
            .OrderBy(e => e.TimestampMs)
            .Select(e => new ObjectiveEventDto
            {
                Type = e.Type,
                SubType = e.SubType,
                TeamId = e.TeamId,
                LaneType = e.LaneType,
                TimestampMs = e.TimestampMs
            })
            .ToList();

        return Ok(dto);
    }

    public async Task<ResponseDto<MatchDetailsDto?>> GetMatchDetailsAsync(string matchId, CancellationToken ct)
    {
        var (match, status) = await LoadMatchAsync(matchId, ct);
        if (match == null) return Fail<MatchDetailsDto>(status, "Mecz nie został znaleziony");

        var teamKills = match.Participants.GroupBy(p => p.TeamId).ToDictionary(g => g.Key, g => g.Sum(p => p.Kills));
        var teamBarons = match.Teams.ToDictionary(t => t.TeamId, t => t.Barons);
        var teamOf = match.Participants
            .Where(p => p.ParticipantNumber > 0)
            .ToDictionary(p => p.ParticipantNumber, p => p.TeamId);

        var dto = new MatchDetailsDto
        {
            MatchId = match.MatchId,
            QueueId = match.QueueId,
            Patch = match.Patch,
            DurationSeconds = match.DurationSeconds,
            PlayedAt = match.PlayedAt,
            HasTimeline = match.HasTimeline,
            Participants = match.Participants
                .OrderBy(p => p.TeamId).ThenBy(p => p.ParticipantNumber)
                .Select(p => new MatchParticipantDetailDto
                {
                    ParticipantNumber = p.ParticipantNumber,
                    Puuid = p.Puuid,
                    GameName = p.GameName,
                    TagLine = p.TagLine,
                    ChampionId = p.ChampionId,
                    ChampionName = p.ChampionName,
                    TeamPosition = p.TeamPosition,
                    TeamId = p.TeamId,
                    IsWin = p.IsWin,
                    Level = p.Level,
                    Kills = p.Kills,
                    Deaths = p.Deaths,
                    Assists = p.Assists,
                    Cs = p.Cs,
                    Gold = p.GoldEarned,
                    Damage = p.TotalDamageDealtToChampions,
                    VisionScore = p.VisionScore,
                    WardsPlaced = p.WardsPlaced,
                    WardsKilled = p.WardsKilled,
                    ControlWards = p.DetectorWardsPlaced,
                    TurretKills = p.TurretKills,
                    KillParticipation = teamKills.GetValueOrDefault(p.TeamId) > 0
                        ? Math.Round((p.Kills + p.Assists) * 100.0 / teamKills[p.TeamId], 1)
                        : 0,
                    Spell1Id = p.Spell1Id,
                    Spell2Id = p.Spell2Id,
                    KeystoneId = p.KeystoneId,
                    SubStyleId = p.SubStyleId,
                    ItemIds = p.ItemIds,
                    SkillOrder = p.SkillOrder,
                    ItemPurchases = p.ItemPurchases
                        .OrderBy(i => i.Order)
                        .Select(i => new ItemPurchaseDto { ItemId = i.ItemId, TimestampMs = i.TimestampMs })
                        .ToList(),
                    CsAt10 = p.CsAt10,
                    GoldAt10 = p.GoldAt10,
                    XpAt10 = p.XpAt10,
                    CsAt15 = p.CsAt15,
                    GoldAt15 = p.GoldAt15,
                    XpAt15 = p.XpAt15,
                    DeathsToGanks = p.DeathsToGanks,
                    GankKills = p.GankKills,
                    RoamCount = p.RoamCount,
                    MinutesOnLane = p.MinutesOnLane,
                    GoldFrames = p.Frames
                        .OrderBy(f => f.Minute)
                        .Select(f => new ParticipantGoldFrameDto { Minute = f.Minute, TotalGold = f.TotalGold, CurrentGold = f.CurrentGold })
                        .ToList(),
                    GoldBreakdown = match.HasTimeline ? ToGoldDto(GoldBreakdown.Calculate(p, match.KillEvents, teamBarons.GetValueOrDefault(p.TeamId))) : null
                })
                .ToList(),
            Kills = match.KillEvents
                .OrderBy(k => k.TimestampMs)
                .Select(k => new KillEventDto
                {
                    TimestampMs = k.TimestampMs,
                    KillerId = k.KillerId,
                    VictimId = k.VictimId,
                    AssistIds = k.AssistIds,
                    X = k.X,
                    Y = k.Y,
                    Bounty = k.Bounty,
                    ShutdownBounty = k.ShutdownBounty
                })
                .ToList(),
            Teamfights = Teamfights.Detect(match.KillEvents, teamOf)
                .Select(f => new TeamfightDto
                {
                    StartMs = f.StartMs,
                    EndMs = f.EndMs,
                    BlueKills = f.BlueKills,
                    RedKills = f.RedKills,
                    WinnerTeamId = f.WinnerTeamId,
                    X = f.X,
                    Y = f.Y
                })
                .ToList()
        };

        return Ok(dto);
    }

    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _matchLocks = new();

    private static bool IsComplete(Match? m) => m != null && m.Teams.Count > 0 && m.HasTimeline;

      private async Task<(Match? match, HttpStatusCode status)> LoadMatchAsync(string matchId, CancellationToken ct)
    {
        var existing = await _matchDb.GetMatchWithDetailsAsync(matchId, ct);
        if (IsComplete(existing)) return (existing, HttpStatusCode.OK);

        var gate = _matchLocks.GetOrAdd(matchId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(ct);
        try
        {
            existing = await _matchDb.GetMatchWithDetailsAsync(matchId, ct);
            if (IsComplete(existing)) return (existing, HttpStatusCode.OK);

            if (existing != null && existing.Teams.Count > 0)
            {
                var tl = await _riotClient.GetMatchTimelineAsync(matchId);
                if (tl.StatusCode != HttpStatusCode.OK || tl.Data == null) return (existing, HttpStatusCode.OK);
                try
                {
                    await _matchDb.AttachTimelineAsync(matchId, tl.Data, ct);
                    return (await _matchDb.GetMatchWithDetailsAsync(matchId, ct) ?? existing, HttpStatusCode.OK);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Nie udało się dokleić timeline do meczu {MatchId}", matchId);
                    return (existing, HttpStatusCode.OK);
                }
            }

            var riot = await _riotClient.GetMatchAsync(matchId);
            if (riot.StatusCode != HttpStatusCode.OK || riot.Data == null)
            {
                return existing != null
                    ? (existing, HttpStatusCode.OK)
                    : (null, riot.StatusCode == HttpStatusCode.OK ? HttpStatusCode.NotFound : riot.StatusCode);
            }

            var fresh = MatchMapper.ToEntity(riot.Data, isCrawled: existing?.IsCrawled ?? false);
            var timeline = await _riotClient.GetMatchTimelineAsync(matchId);
            if (timeline.StatusCode == HttpStatusCode.OK && timeline.Data != null)
                TimelineMapper.Apply(fresh, timeline.Data);
            try
            {
                if (existing == null) await _matchDb.TrySaveMatchAsync(fresh, ct);
                else await _matchDb.ReplaceMatchAsync(fresh, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Nie udało się zapisać meczu {MatchId}", matchId);
            }
            return (fresh, HttpStatusCode.OK);
        }
        finally
        {
            gate.Release();
        }
    }

    private static LanePlayerDto ToLanePlayer(MatchParticipant p, double minutes) => new()
    {
        Puuid = p.Puuid,
        GameName = p.GameName,
        TagLine = p.TagLine,
        ChampionId = p.ChampionId,
        ChampionName = p.ChampionName,
        TeamPosition = p.TeamPosition,
        TeamId = p.TeamId,
        Level = p.Level,
        Kills = p.Kills,
        Deaths = p.Deaths,
        Assists = p.Assists,
        Kda = Kda(p.Kills, p.Deaths, p.Assists),
        DamagePerMinute = Math.Round(p.TotalDamageDealtToChampions / minutes, 1),
        GoldPerMinute = Math.Round(p.GoldEarned / minutes, 1),
        CsPerMinute = Math.Round(p.Cs / minutes, 1),
        VisionScore = p.VisionScore,
        VisionPerMinute = Math.Round(p.VisionScore / minutes, 2),
        LaneCsAt10 = p.LaneCsAt10,
        CsAt10 = p.CsAt10,
        GoldAt10 = p.GoldAt10,
        XpAt10 = p.XpAt10,
        DeathsToGanks = p.DeathsToGanks,
        GankKills = p.GankKills,
        RoamCount = p.RoamCount,
        MinutesOnLane = p.MinutesOnLane
    };

    private static GoldBreakdownDto ToGoldDto(GoldBreakdownInfo g) => new()
    {
        Kills = g.Kills,
        Structures = g.Structures,
        Baron = g.Baron,
        Farm = g.Farm,
        Passive = g.Passive,
        Total = g.Total
    };

    private static double Kda(int k, int d, int a) => Math.Round((k + a) / (double)Math.Max(d, 1), 2);

    private static ResponseDto<T?> Ok<T>(T data) =>
        new() { IsSuccess = true, StatusCode = HttpStatusCode.OK, Message = "success", Data = data };

    private static ResponseDto<T?> Fail<T>(HttpStatusCode status, string message) =>
        new() { IsSuccess = false, StatusCode = status, Message = message, Data = default };
}
