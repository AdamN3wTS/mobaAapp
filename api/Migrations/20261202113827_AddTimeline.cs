using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    public partial class AddTimeline : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CsAt10",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CsAt15",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GoldAt10",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GoldAt15",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParticipantNumber",
                table: "matchParticipants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SkillOrder",
                table: "matchParticipants",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "XpAt10",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "XpAt15",
                table: "matchParticipants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasTimeline",
                table: "matches",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "matchKillEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<string>(type: "text", nullable: false),
                    TimestampMs = table.Column<long>(type: "bigint", nullable: false),
                    KillerId = table.Column<int>(type: "integer", nullable: false),
                    VictimId = table.Column<int>(type: "integer", nullable: false),
                    AssistIds = table.Column<List<int>>(type: "integer[]", nullable: false),
                    X = table.Column<int>(type: "integer", nullable: false),
                    Y = table.Column<int>(type: "integer", nullable: false),
                    Bounty = table.Column<int>(type: "integer", nullable: false),
                    ShutdownBounty = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_matchKillEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_matchKillEvents_matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "matches",
                        principalColumn: "MatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "matchObjectiveEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    SubType = table.Column<string>(type: "text", nullable: true),
                    TeamId = table.Column<int>(type: "integer", nullable: false),
                    LaneType = table.Column<string>(type: "text", nullable: true),
                    TimestampMs = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_matchObjectiveEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_matchObjectiveEvents_matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "matches",
                        principalColumn: "MatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "participantFrames",
                columns: table => new
                {
                    MatchParticipantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Minute = table.Column<int>(type: "integer", nullable: false),
                    TotalGold = table.Column<int>(type: "integer", nullable: false),
                    CurrentGold = table.Column<int>(type: "integer", nullable: false),
                    Xp = table.Column<int>(type: "integer", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    Cs = table.Column<int>(type: "integer", nullable: false),
                    X = table.Column<int>(type: "integer", nullable: false),
                    Y = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_participantFrames", x => new { x.MatchParticipantId, x.Minute });
                    table.ForeignKey(
                        name: "FK_participantFrames_matchParticipants_MatchParticipantId",
                        column: x => x.MatchParticipantId,
                        principalTable: "matchParticipants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "participantItemPurchases",
                columns: table => new
                {
                    MatchParticipantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    ItemId = table.Column<int>(type: "integer", nullable: false),
                    TimestampMs = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_participantItemPurchases", x => new { x.MatchParticipantId, x.Order });
                    table.ForeignKey(
                        name: "FK_participantItemPurchases_matchParticipants_MatchParticipant~",
                        column: x => x.MatchParticipantId,
                        principalTable: "matchParticipants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_matchKillEvents_MatchId",
                table: "matchKillEvents",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_matchObjectiveEvents_MatchId",
                table: "matchObjectiveEvents",
                column: "MatchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "matchKillEvents");

            migrationBuilder.DropTable(
                name: "matchObjectiveEvents");

            migrationBuilder.DropTable(
                name: "participantFrames");

            migrationBuilder.DropTable(
                name: "participantItemPurchases");

            migrationBuilder.DropColumn(
                name: "CsAt10",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "CsAt15",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "GoldAt10",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "GoldAt15",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "ParticipantNumber",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "SkillOrder",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "XpAt10",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "XpAt15",
                table: "matchParticipants");

            migrationBuilder.DropColumn(
                name: "HasTimeline",
                table: "matches");
        }
    }
}
