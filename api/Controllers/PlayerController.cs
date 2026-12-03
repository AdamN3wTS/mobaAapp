using Microsoft.AspNetCore.Mvc;
using Api.DTOs;
using api.IServices;
using api.Helpers;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/player")]
    [Produces("application/json")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;
        private readonly IAccountInfoService _accountInfoService;
        
        public PlayerController(IPlayerService playerService, IAccountInfoService accountInfoService)
        {
            _playerService = playerService;
            _accountInfoService = accountInfoService;
        }

        [HttpGet("account-info/{nick}/{tag}")]
        public async Task<IActionResult> GetAccountInfo(string nick, string tag)
        {
            var result = await _accountInfoService.GetFullAccountInfoAsync(nick, tag);
            return StatusCodeHelper.SafeResponse(this, result);
        }

        [HttpGet("get/{gameName}/{tagLine}")]
        public async Task<IActionResult> GetPlayerProfile([FromRoute] string gameName, [FromRoute] string tagLine)
        {
            if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tagLine))
            {
                return BadRequest("GameName oraz TagLine nie mogą być puste.");
            }

            var profile = await _playerService.GetProfileAsync(gameName, tagLine);
            if (profile == null) return NotFound("Gracz nie został znaleziony.");

            

            return Ok(profile);
        }


        [HttpGet("search")]
        public async Task<IActionResult> SearchPlayers([FromQuery] string q, CancellationToken ct)
        {
            var result = await _playerService.SearchPlayersAsync(q ?? "", ct);
            return Ok(result);
        }

        [HttpGet("{puuid}/matches")]
        [ProducesResponseType(typeof(PaginatedMatchHistoryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMatchHistory(
            [FromRoute] string puuid, 
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 5)
        {
            var result = await _playerService.GetMatchHistoryAsync(puuid, page, pageSize);

            if (!result.IsSuccess)
                return StatusCode((int)result.StatusCode, result.Message);

            return Ok(result.Data);
        }
    }
}