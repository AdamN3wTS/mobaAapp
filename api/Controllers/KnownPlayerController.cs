using api.IDbServices;
using Api.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/known-player")]
    public class KnownPlayerController : ControllerBase
    {
        private readonly IKnownPlayerDbService _knownPlayerDbService;

        public KnownPlayerController(IKnownPlayerDbService knownPlayerDbService)
        {
            _knownPlayerDbService = knownPlayerDbService;
        }

        [HttpGet("random")]
        public async Task<IActionResult> GetRandom(CancellationToken cancellationToken)
        {
            var player = await _knownPlayerDbService.GetRandomKnownPlayerAsync(cancellationToken);
            if (player is null)
            {
                return NotFound(new { message = "Brak znanych graczy w bazie." });
            }

            return Ok(new RandomPlayerDto
            {
                GameName = player.GameName,
                TagLine = player.TagLine
            });
        }
    }
}
