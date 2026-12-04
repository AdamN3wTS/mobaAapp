using api.IDbServices;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/crawler")]
    public class CrawlPlayerController : ControllerBase
    {
        private readonly ICrawlPlayerDbService _crawlPlayerDbService;

        public CrawlPlayerController(ICrawlPlayerDbService crawlPlayerDbService)
        {
            _crawlPlayerDbService = crawlPlayerDbService;
        }

        [HttpGet("players")]
        public async Task<IActionResult> GetPlayers(CancellationToken cancellationToken)
        {
            var players = await _crawlPlayerDbService.GetPlayersAsync(cancellationToken);
            return Ok(players);
        }
    }
}
