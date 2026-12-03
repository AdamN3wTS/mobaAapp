using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    public partial class AddKnownPlayers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_matchParticipants_GameName",
                table: "matchParticipants");

            migrationBuilder.CreateTable(
                name: "knownPlayers",
                columns: table => new
                {
                    Puuid = table.Column<string>(type: "text", nullable: false),
                    GameName = table.Column<string>(type: "text", nullable: false),
                    TagLine = table.Column<string>(type: "text", nullable: false),
                    NameLower = table.Column<string>(type: "text", nullable: false),
                    TagLower = table.Column<string>(type: "text", nullable: false),
                    ChampionId = table.Column<int>(type: "integer", nullable: false),
                    ChampionName = table.Column<string>(type: "text", nullable: false),
                    Games = table.Column<int>(type: "integer", nullable: false),
                    LastPlayedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_knownPlayers", x => x.Puuid);
                });

            migrationBuilder.CreateIndex(
                name: "IX_knownPlayers_NameLower",
                table: "knownPlayers",
                column: "NameLower")
                .Annotation("Npgsql:IndexOperators", new[] { "text_pattern_ops" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "knownPlayers");

            migrationBuilder.CreateIndex(
                name: "IX_matchParticipants_GameName",
                table: "matchParticipants",
                column: "GameName")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });
        }
    }
}
