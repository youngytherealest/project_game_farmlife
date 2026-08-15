using FarmLife.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmLife.Api.Data;

public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
    {
    }

    public DbSet<PlayerProfile> PlayerProfiles => Set<PlayerProfile>();
    public DbSet<ItemDefinition> ItemDefinitions => Set<ItemDefinition>();
    public DbSet<PlayerInventoryItem> PlayerInventoryItems => Set<PlayerInventoryItem>();
    public DbSet<FarmPlot> FarmPlots => Set<FarmPlot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var demoPlayerId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        modelBuilder.Entity<PlayerProfile>().HasData(
            new PlayerProfile
            {
                Id = demoPlayerId,
                DisplayName = "Nông Dân Thử Nghiệm",
                Level = 1,
                Exp = 0,
                Coins = 500,
                Energy = 30
            }
        );

        modelBuilder.Entity<ItemDefinition>().HasData(
            new ItemDefinition
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222221"),
                Code = "carrot_seed",
                Name = "Hạt cà rốt",
                ItemType = "Hạt giống",
                Rarity = "Thường",
                SellPrice = 1,
                Stackable = true
            },
            new ItemDefinition
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Code = "carrot_crop",
                Name = "Cà rốt",
                ItemType = "Nông sản",
                Rarity = "Thường",
                SellPrice = 5,
                Stackable = true
            },
            new ItemDefinition
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222223"),
                Code = "fire_seed",
                Name = "Hạt lửa",
                ItemType = "Hạt chiến đấu",
                Rarity = "Hiếm",
                SellPrice = 20,
                Stackable = true
            }
        );

        modelBuilder.Entity<PlayerInventoryItem>().HasData(
            new PlayerInventoryItem
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333331"),
                PlayerProfileId = demoPlayerId,
                ItemCode = "carrot_seed",
                Quantity = 5
            },
            new PlayerInventoryItem
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333332"),
                PlayerProfileId = demoPlayerId,
                ItemCode = "carrot_crop",
                Quantity = 0
            },
            new PlayerInventoryItem
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                PlayerProfileId = demoPlayerId,
                ItemCode = "fire_seed",
                Quantity = 1
            }
        );

        modelBuilder.Entity<FarmPlot>().HasData(
            new FarmPlot
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444441"),
                PlayerProfileId = demoPlayerId,
                PlotIndex = 1,
                State = "Empty"
            },
            new FarmPlot
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444442"),
                PlayerProfileId = demoPlayerId,
                PlotIndex = 2,
                State = "Empty"
            },
            new FarmPlot
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444443"),
                PlayerProfileId = demoPlayerId,
                PlotIndex = 3,
                State = "Empty"
            },
            new FarmPlot
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                PlayerProfileId = demoPlayerId,
                PlotIndex = 4,
                State = "Empty"
            },
            new FarmPlot
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444445"),
                PlayerProfileId = demoPlayerId,
                PlotIndex = 5,
                State = "Empty"
            },
            new FarmPlot
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444446"),
                PlayerProfileId = demoPlayerId,
                PlotIndex = 6,
                State = "Empty"
            }
        );
    }
}
