using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FarmLife.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFarmPlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FarmPlots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlayerProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlotIndex = table.Column<int>(type: "integer", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    CropItemCode = table.Column<string>(type: "text", nullable: true),
                    PlantedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReadyAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FarmPlots", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "FarmPlots",
                columns: new[] { "Id", "PlayerProfileId", "PlotIndex", "State" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444441"), new Guid("11111111-1111-1111-1111-111111111111"), 1, "Empty" },
                    { new Guid("44444444-4444-4444-4444-444444444442"), new Guid("11111111-1111-1111-1111-111111111111"), 2, "Empty" },
                    { new Guid("44444444-4444-4444-4444-444444444443"), new Guid("11111111-1111-1111-1111-111111111111"), 3, "Empty" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new Guid("11111111-1111-1111-1111-111111111111"), 4, "Empty" },
                    { new Guid("44444444-4444-4444-4444-444444444445"), new Guid("11111111-1111-1111-1111-111111111111"), 5, "Empty" },
                    { new Guid("44444444-4444-4444-4444-444444444446"), new Guid("11111111-1111-1111-1111-111111111111"), 6, "Empty" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FarmPlots");
        }
    }
}
