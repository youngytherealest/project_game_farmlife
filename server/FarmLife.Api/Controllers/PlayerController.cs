using FarmLife.Api.Dtos;
using FarmLife.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmLife.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _playerService;

    public PlayerController(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    [HttpGet("{playerId:guid}")]
    public async Task<ActionResult<PlayerProfileDto>> GetProfile(Guid playerId)
    {
        var playerProfile = await _playerService.GetPlayerProfileAsync(playerId);

        if (playerProfile is null)
        {
            return NotFound();
        }

        return Ok(playerProfile);
    }
}
