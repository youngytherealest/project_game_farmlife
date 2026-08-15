using FarmLife.Api.Data;
using FarmLife.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FarmLife.Api.Services;

public class FarmService : IFarmService
{
    private readonly GameDbContext _dbContext;

    public FarmService(GameDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<FarmStateDto> GetFarmStateAsync(Guid playerId)
    {
        var plots = await _dbContext.FarmPlots
            .AsNoTracking()
            .Where(plot => plot.PlayerProfileId == playerId)
            .OrderBy(plot => plot.PlotIndex)
            .Select(plot => new FarmPlotDto
            {
                Id = plot.Id,
                PlotIndex = plot.PlotIndex,
                State = plot.State,
                CropItemCode = plot.CropItemCode,
                PlantedAt = plot.PlantedAt,
                ReadyAt = plot.ReadyAt
            })
            .ToListAsync();

        return new FarmStateDto
        {
            PlayerProfileId = playerId,
            Plots = plots
        };
    }
}
