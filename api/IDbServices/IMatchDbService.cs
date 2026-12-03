using System;
using api.DbModels;

namespace api.IDbServices;

public interface IMatchDbService 
{
    public  Task<bool> IsMatchExistByMatchIdAsync(string matchId,CancellationToken ct);
    public  Task<bool> AddMatchAsync(Match match, CancellationToken ct);
    public  Task<Match?> GetLatestMatch(CancellationToken ct);
    public  Task<HashSet<string>> GetExistingMatchIdsAsync(List<string> ids, CancellationToken ct);
    public  Task DeleteMatchesBeforePatchAsync(string patch,CancellationToken ct);
    public  Task<long> GetFirstMatchInCurrnetPatch(string riotPatch);
    public  Task<int> GetMatchesCountAsync(CancellationToken ct);
    public  Task<Match?> GetMatchWithDetailsAsync(string matchId, CancellationToken ct);
    public  Task<int> CountCrawledInPatchAsync(string patch, CancellationToken ct);
    public  Task<DateTime?> GetPatchStartAsync(string patch, CancellationToken ct);
    public  Task<bool> TrySaveMatchAsync(Match match, CancellationToken ct);
    public  Task ReplaceMatchAsync(Match match, CancellationToken ct);
    public  Task<List<Match>> GetMatchesWithParticipantsAsync(List<string> matchIds, CancellationToken ct);
    public  Task<List<Api.DTOs.PlayerSearchHitDTO>> SearchPlayersAsync(string namePrefix, string? tagPrefix, int take, CancellationToken ct);
    public  Task BackfillKnownPlayersAsync(CancellationToken ct);
    public  Task AttachTimelineAsync(string matchId, api.Models.Timeline.TimelineDto timeline, CancellationToken ct);



}
