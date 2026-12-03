using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    public partial class AddMatchStats : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DamagePerMinute",
                table: "matchParticipants",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "EarlyGankKills",
                table: "matchParticipants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EarlyRoamKills",
                table: "matchParticipants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "GoldPerMinute",
                table: "matchParticipants",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "LaneCsAt10",
                table: "matchParticipants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TurretPlatesTaken",
                table: "matchParticipants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "VisionPerMinute",
                table: "matchParticipants",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateTable(
                name: "matchTeams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<string>(type: "text", nullable: false),
                    TeamId = table.Column<int>(type: "integer", nullable: false),
                    IsWin = table.Column<bool>(type: "boolean", nullable: false),
                    Kills = table.Column<int>(type: "integer", nullable: false),
                    Dragons = table.Column<int>(type: "integer", nullable: false),
                    Barons = table.Column<int>(type: "integer", nullable: false),
                    Heralds = table.Column<int>(type: "integer", nullable: false),
                    Grubs = table.Column<int>(type: "integer", nullable: false),
                    Atakhans = table.Column<int>(type: "integer", nullable: false),
                    Towers = table.Column<int>(type: "integer", nullable: false),
                    Inhibitors = table.Column<int>(type: "integer", nullable: false),
                    FirstBlood = table.Column<bool>(type: "boolean", nullable: false),
                    FirstTower = table.Column<bool>(type: "boolean", nullable: false),
                    FirstDragon = table.Column<bool>(type: "boolean", nullable: false),
                    FirstBaron = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_matchTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_matchTeams_matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "matches",
                        principalColumn: "MatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_matchTeams_MatchId",
                table: "matchTeams",
                column: "MatchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "matchTeams");

            migrationBuilder.DropColumn(
                name: "DamagePerMinute",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "EarlyGankKills",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "EarlyRoamKills",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "GoldPerMinute",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "LaneCsAt10",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "TurretPlatesTaken",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "VisionPerMinute",
                table: "matchParticipants");
        }
    }
}
