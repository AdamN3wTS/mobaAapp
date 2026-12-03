using api.Models;
using Api.DTOs;

namespace api.IServices;

public interface IMatchService
{
    Task<ResponseDto<LaneComparisonDto?>> GetLaneComparisonAsync(string matchId, string puuid, CancellationToken ct);
    Task<ResponseDto<List<TeamStatsDto>?>> GetTeamStatsAsync(string matchId, CancellationToken ct);
    Task<ResponseDto<MatchTimelineDto?>> GetTimelineAsync(string matchId, CancellationToken ct);
    Task<ResponseDto<MatchDetailsDto?>> GetMatchDetailsAsync(string matchId, CancellationToken ct);
}
