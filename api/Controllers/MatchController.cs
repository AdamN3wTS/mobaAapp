using api.Helpers;
using api.IServices;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchController : ControllerBase
    {
        private readonly IMatchService _matchService;

        public MatchController(IMatchService matchService)
        {
            _matchService = matchService;
        }

        [HttpGet("{matchId}")]
        public async Task<IActionResult> GetMatchDetails(string matchId, CancellationToken ct)
        {
            var result = await _matchService.GetMatchDetailsAsync(matchId, ct);
            return StatusCodeHelper.SafeResponse(this, result);
        }

        [HttpGet("{matchId}/lane/{puuid}")]
        public async Task<IActionResult> GetLaneComparison(string matchId, string puuid, CancellationToken ct)
        {
            var result = await _matchService.GetLaneComparisonAsync(matchId, puuid, ct);
            return StatusCodeHelper.SafeResponse(this, result);
        }

        [HttpGet("{matchId}/teams")]
        public async Task<IActionResult> GetTeamStats(string matchId, CancellationToken ct)
        {
            var result = await _matchService.GetTeamStatsAsync(matchId, ct);
            return StatusCodeHelper.SafeResponse(this, result);
        }

        [HttpGet("{matchId}/timeline")]
        public async Task<IActionResult> GetTimeline(string matchId, CancellationToken ct)
        {
            var result = await _matchService.GetTimelineAsync(matchId, ct);
            return StatusCodeHelper.SafeResponse(this, result);
        }
    }
}
