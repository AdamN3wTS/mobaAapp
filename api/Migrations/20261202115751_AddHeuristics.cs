using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    public partial class AddHeuristics : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TeamfightsWon",
                table: "matchTeams",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeathsToGanks",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GankKills",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinutesOnLane",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoamCount",
                table: "matchParticipants",
                type: "integer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeamfightsWon",
                table: "matchTeams");

            migrationBuilder.DropColumn(
                name: "DeathsToGanks",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "GankKills",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "MinutesOnLane",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "RoamCount",
                table: "matchParticipants");
        }
    }
}
