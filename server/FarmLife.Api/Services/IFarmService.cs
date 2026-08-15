using FarmLife.Api.Dtos;

namespace FarmLife.Api.Services;

public interface IFarmService
{
    Task<FarmStateDto> GetFarmStateAsync(Guid playerId);
}
