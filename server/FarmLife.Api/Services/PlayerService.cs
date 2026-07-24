using FarmLife.Api.Data;
using FarmLife.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FarmLife.Api.Services;

public class PlayerService : IPlayerService
{
    private readonly GameDbContext _dbContext;

    public PlayerService(GameDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PlayerProfileDto?> GetPlayerProfileAsync(Guid playerId)
    {
        var player = await _dbContext.PlayerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(player => player.Id == playerId);

        if (player is null)
        {
            return null;
        }

        var inventoryItems = await _dbContext.PlayerInventoryItems
            .AsNoTracking()
            .Where(item => item.PlayerProfileId == playerId)
            .Join(
                _dbContext.ItemDefinitions.AsNoTracking(),
                inventoryItem => inventoryItem.ItemCode,
                itemDefinition => itemDefinition.Code,
                (inventoryItem, itemDefinition) => new InventoryItemDto
                {
                    ItemCode = itemDefinition.Code,
                    ItemName = itemDefinition.Name,
                    ItemType = itemDefinition.ItemType,
                    Rarity = itemDefinition.Rarity,
                    SellPrice = itemDefinition.SellPrice,
                    Quantity = inventoryItem.Quantity
                })
            .OrderBy(item => item.ItemName)
            .ToListAsync();

        return new PlayerProfileDto
        {
            Id = player.Id,
            DisplayName = player.DisplayName,
            Level = player.Level,
            Exp = player.Exp,
            Coins = player.Coins,
            Energy = player.Energy,
            InventoryItems = inventoryItems
        };
    }
}
