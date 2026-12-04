using api.IServices;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/champion")]
    public class ChampionController : ControllerBase
    {
        private readonly IChampionService _championService;

        public ChampionController(IChampionService championService)
        {
            _championService = championService;
        }

        [HttpGet("{championName}/{teamPosition}")]
        public async Task<IActionResult> GetChampion(string championName, string teamPosition, CancellationToken cancellationToken)
        {
            var result = await _championService.GetChampionStatsAsync(championName, teamPosition, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{championName}")]
        public async Task<IActionResult> GetChampionPositions(string championName, CancellationToken cancellationToken)
        {
            var result = await _championService.GetChampionPositionsAsync(championName, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpGet("search/{query}")]
        public async Task<IActionResult> SearchChampions(string query, CancellationToken cancellationToken)
        {
            var result = await _championService.SearchChampionsAsync(query, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }
    }
}
