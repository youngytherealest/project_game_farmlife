using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FarmLife.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemDefinitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ItemType = table.Column<string>(type: "text", nullable: false),
                    Rarity = table.Column<string>(type: "text", nullable: false),
                    SellPrice = table.Column<int>(type: "integer", nullable: false),
                    Stackable = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerInventoryItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlayerProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCode = table.Column<string>(type: "text", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerInventoryItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    Exp = table.Column<int>(type: "integer", nullable: false),
                    Coins = table.Column<int>(type: "integer", nullable: false),
                    Energy = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerProfiles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ItemDefinitions",
                columns: new[] { "Id", "Code", "ItemType", "Name", "Rarity", "SellPrice", "Stackable" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222221"), "carrot_seed", "Hạt giống", "Hạt cà rốt", "Thường", 1, true },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "carrot_crop", "Nông sản", "Cà rốt", "Thường", 5, true },
                    { new Guid("22222222-2222-2222-2222-222222222223"), "fire_seed", "Hạt chiến đấu", "Hạt lửa", "Hiếm", 20, true }
                });

            migrationBuilder.InsertData(
                table: "PlayerInventoryItems",
                columns: new[] { "Id", "ItemCode", "PlayerProfileId", "Quantity" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333331"), "carrot_seed", new Guid("11111111-1111-1111-1111-111111111111"), 5 },
                    { new Guid("33333333-3333-3333-3333-333333333332"), "carrot_crop", new Guid("11111111-1111-1111-1111-111111111111"), 0 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "fire_seed", new Guid("11111111-1111-1111-1111-111111111111"), 1 }
                });

            migrationBuilder.InsertData(
                table: "PlayerProfiles",
                columns: new[] { "Id", "Coins", "DisplayName", "Energy", "Exp", "Level" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), 500, "Nông Dân Thử Nghiệm", 30, 0, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemDefinitions");

            migrationBuilder.DropTable(
                name: "PlayerInventoryItems");

            migrationBuilder.DropTable(
                name: "PlayerProfiles");
        }
    }
}
