using FarmLife.Api.Dtos;
using FarmLife.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmLife.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmController : ControllerBase
{
    private readonly IFarmService _farmService;

    public FarmController(IFarmService farmService)
    {
        _farmService = farmService;
    }

    [HttpGet("{playerId:guid}")]
    public async Task<ActionResult<FarmStateDto>> GetFarmState(Guid playerId)
    {
        var farmState = await _farmService.GetFarmStateAsync(playerId);

        return Ok(farmState);
    }
}
