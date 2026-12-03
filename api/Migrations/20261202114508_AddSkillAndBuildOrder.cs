using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    public partial class AddSkillAndBuildOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "championStatsBuildOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChampionStatsInfoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Item1 = table.Column<int>(type: "integer", nullable: false),
                    Item2 = table.Column<int>(type: "integer", nullable: false),
                    Item3 = table.Column<int>(type: "integer", nullable: false),
                    Games = table.Column<int>(type: "integer", nullable: false),
                    WinRate = table.Column<double>(type: "double precision", nullable: false),
                    PickRate = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_championStatsBuildOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_championStatsBuildOrders_championStatsInfos_ChampionStatsIn~",
                        column: x => x.ChampionStatsInfoId,
                        principalTable: "championStatsInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "championStatsSkillOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChampionStatsInfoId = table.Column<Guid>(type: "uuid", nullable: false),
                    SkillOrder = table.Column<string>(type: "text", nullable: false),
                    Games = table.Column<int>(type: "integer", nullable: false),
                    WinRate = table.Column<double>(type: "double precision", nullable: false),
                    PickRate = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_championStatsSkillOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_championStatsSkillOrders_championStatsInfos_ChampionStatsIn~",
                        column: x => x.ChampionStatsInfoId,
                        principalTable: "championStatsInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_championStatsBuildOrders_ChampionStatsInfoId",
                table: "championStatsBuildOrders",
                column: "ChampionStatsInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_championStatsSkillOrders_ChampionStatsInfoId",
                table: "championStatsSkillOrders",
                column: "ChampionStatsInfoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "championStatsBuildOrders");

            migrationBuilder.DropTable(
                name: "championStatsSkillOrders");
        }
    }
}
