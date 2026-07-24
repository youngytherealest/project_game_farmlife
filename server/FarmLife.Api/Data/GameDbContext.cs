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
    }
}