using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    public partial class AddMinionSplit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "JungleMinions",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LaneMinions",
                table: "matchParticipants",
                type: "integer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JungleMinions",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "LaneMinions",
                table: "matchParticipants");
        }
    }
}
