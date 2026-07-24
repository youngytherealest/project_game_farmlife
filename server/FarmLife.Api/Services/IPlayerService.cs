using FarmLife.Api.Dtos;

namespace FarmLife.Api.Services;

public interface IPlayerService
{
    Task<PlayerProfileDto?> GetPlayerProfileAsync(Guid playerId);
}
