using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using api.Data;

#nullable disable

namespace api.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261202121910_AddKnownPlayers")]
    partial class AddKnownPlayers
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.13")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.HasPostgresExtension(modelBuilder, "pg_trgm");
            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("api.DbModels.ChampionStatsBuildOrder", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<int>("Item1")
                        .HasColumnType("integer");

                    b.Property<int>("Item2")
                        .HasColumnType("integer");

                    b.Property<int>("Item3")
                        .HasColumnType("integer");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("championStatsBuildOrders");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsInfo", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<double>("BanRate")
                        .HasColumnType("double precision");

                    b.Property<int>("ChampionId")
                        .HasColumnType("integer");

                    b.Property<string>("ChampionName")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("timestamp with time zone");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<string>("Patch")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<string>("TeamPosition")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.ToTable("championStatsInfos");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsItems", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<int>("ItemId")
                        .HasColumnType("integer");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("championStatsItems");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsRune", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<int>("PerkId")
                        .HasColumnType("integer");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("ChampionStatsRune");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsRunePage", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<int>("KeystoneId")
                        .HasColumnType("integer");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<int>("PrimaryStyleId")
                        .HasColumnType("integer");

                    b.Property<int>("SubStyleId")
                        .HasColumnType("integer");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("ChampionStatsRunePage");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsShard", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<int>("DefensePerk")
                        .HasColumnType("integer");

                    b.Property<int>("FlexPerk")
                        .HasColumnType("integer");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<int>("OffensePerk")
                        .HasColumnType("integer");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("ChampionStatsShard");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsSkillOrder", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<string>("SkillOrder")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<double>("WinRate")
                        .HasColumnType("double precision");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("championStatsSkillOrders");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsSpells", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("ChampionStatsInfoId")
                        .HasColumnType("uuid");

                    b.Property<double>("PickRate")
                        .HasColumnType("double precision");

                    b.Property<int>("Spell1Id")
                        .HasColumnType("integer");

                    b.Property<int>("Spell2Id")
                        .HasColumnType("integer");

                    b.HasKey("Id");

                    b.HasIndex("ChampionStatsInfoId");

                    b.ToTable("championStatsSpells");
                });

            modelBuilder.Entity("api.DbModels.CrawlPlayer", b =>
                {
                    b.Property<string>("Puuid")
                        .HasColumnType("text");

                    b.Property<int>("EmptyCrawls")
                        .HasColumnType("integer");

                    b.Property<DateTime?>("LastCrawledAt")
                        .HasColumnType("timestamp with time zone");

                    b.Property<string>("Platform")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<string>("Tier")
                        .HasColumnType("text");

                    b.HasKey("Puuid");

                    b.ToTable("crawlPlayers");
                });

            modelBuilder.Entity("api.DbModels.KnownPlayer", b =>
                {
                    b.Property<string>("Puuid")
                        .HasColumnType("text");

                    b.Property<int>("ChampionId")
                        .HasColumnType("integer");

                    b.Property<string>("ChampionName")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<string>("GameName")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("Games")
                        .HasColumnType("integer");

                    b.Property<DateTime>("LastPlayedAt")
                        .HasColumnType("timestamp with time zone");

                    b.Property<string>("NameLower")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<string>("TagLine")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<string>("TagLower")
                        .IsRequired()
                        .HasColumnType("text");

                    b.HasKey("Puuid");

                    b.HasIndex("NameLower");

                    NpgsqlIndexBuilderExtensions.HasOperators(b.HasIndex("NameLower"), new[] { "text_pattern_ops" });

                    b.ToTable("knownPlayers");
                });

            modelBuilder.Entity("api.DbModels.Match", b =>
                {
                    b.Property<string>("MatchId")
                        .HasColumnType("text");

                    b.Property<int>("DurationSeconds")
                        .HasColumnType("integer");

                    b.Property<bool>("HasTimeline")
                        .HasColumnType("boolean");

                    b.Property<bool>("IsCrawled")
                        .HasColumnType("boolean");

                    b.Property<string>("Patch")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<DateTime>("PlayedAt")
                        .HasColumnType("timestamp with time zone");

                    b.Property<int>("QueueId")
                        .HasColumnType("integer");

                    b.HasKey("MatchId");

                    b.ToTable("matches");
                });

            modelBuilder.Entity("api.DbModels.MatchBan", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<int>("ChampionId")
                        .HasColumnType("integer");

                    b.Property<string>("MatchId")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("TeamId")
                        .HasColumnType("integer");

                    b.HasKey("Id");

                    b.HasIndex("MatchId");

                    b.ToTable("matchBans");
                });

            modelBuilder.Entity("api.DbModels.MatchKillEvent", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.PrimitiveCollection<List<int>>("AssistIds")
                        .IsRequired()
                        .HasColumnType("integer[]");

                    b.Property<int>("Bounty")
                        .HasColumnType("integer");

                    b.Property<int>("KillerId")
                        .HasColumnType("integer");

                    b.Property<string>("MatchId")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("ShutdownBounty")
                        .HasColumnType("integer");

                    b.Property<long>("TimestampMs")
                        .HasColumnType("bigint");

                    b.Property<int>("VictimId")
                        .HasColumnType("integer");

                    b.Property<int>("X")
                        .HasColumnType("integer");

                    b.Property<int>("Y")
                        .HasColumnType("integer");

                    b.HasKey("Id");

                    b.HasIndex("MatchId");

                    b.ToTable("matchKillEvents");
                });

            modelBuilder.Entity("api.DbModels.MatchObjectiveEvent", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<string>("LaneType")
                        .HasColumnType("text");

                    b.Property<string>("MatchId")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<string>("SubType")
                        .HasColumnType("text");

                    b.Property<int>("TeamId")
                        .HasColumnType("integer");

                    b.Property<long>("TimestampMs")
                        .HasColumnType("bigint");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasColumnType("text");

                    b.HasKey("Id");

                    b.HasIndex("MatchId");

                    b.ToTable("matchObjectiveEvents");
                });

            modelBuilder.Entity("api.DbModels.MatchParticipant", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<int>("Assists")
                        .HasColumnType("integer");

                    b.Property<int>("ChampionId")
                        .HasColumnType("integer");

                    b.Property<string>("ChampionName")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("Cs")
                        .HasColumnType("integer");

                    b.Property<int?>("CsAt10")
                        .HasColumnType("integer");

                    b.Property<int?>("CsAt15")
                        .HasColumnType("integer");

                    b.Property<double>("DamagePerMinute")
                        .HasColumnType("double precision");

                    b.Property<int>("Deaths")
                        .HasColumnType("integer");

                    b.Property<int?>("DeathsToGanks")
                        .HasColumnType("integer");

                    b.Property<int>("DefensePerk")
                        .HasColumnType("integer");

                    b.Property<int>("DetectorWardsPlaced")
                        .HasColumnType("integer");

                    b.Property<int>("EarlyGankKills")
                        .HasColumnType("integer");

                    b.Property<int>("EarlyRoamKills")
                        .HasColumnType("integer");

                    b.Property<int>("FlexPerk")
                        .HasColumnType("integer");

                    b.Property<string>("GameName")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int?>("GankKills")
                        .HasColumnType("integer");

                    b.Property<int?>("GoldAt10")
                        .HasColumnType("integer");

                    b.Property<int?>("GoldAt15")
                        .HasColumnType("integer");

                    b.Property<int>("GoldEarned")
                        .HasColumnType("integer");

                    b.Property<double>("GoldPerMinute")
                        .HasColumnType("double precision");

                    b.Property<int>("InhibitorKills")
                        .HasColumnType("integer");

                    b.Property<bool>("IsWin")
                        .HasColumnType("boolean");

                    b.PrimitiveCollection<List<int>>("ItemIds")
                        .IsRequired()
                        .HasColumnType("integer[]");

                    b.Property<int?>("JungleMinions")
                        .HasColumnType("integer");

                    b.Property<int>("KeystoneId")
                        .HasColumnType("integer");

                    b.Property<int>("Kills")
                        .HasColumnType("integer");

                    b.Property<int>("LaneCsAt10")
                        .HasColumnType("integer");

                    b.Property<int?>("LaneMinions")
                        .HasColumnType("integer");

                    b.Property<int>("Level")
                        .HasColumnType("integer");

                    b.Property<string>("MatchId")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int?>("MinutesOnLane")
                        .HasColumnType("integer");

                    b.Property<int>("OffensePerk")
                        .HasColumnType("integer");

                    b.Property<int>("ParticipantNumber")
                        .HasColumnType("integer");

                    b.Property<int>("PrimaryStyleId")
                        .HasColumnType("integer");

                    b.Property<string>("Puuid")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int?>("RoamCount")
                        .HasColumnType("integer");

                    b.Property<string>("SkillOrder")
                        .HasColumnType("text");

                    b.Property<int>("Spell1Id")
                        .HasColumnType("integer");

                    b.Property<int>("Spell2Id")
                        .HasColumnType("integer");

                    b.Property<int>("SubStyleId")
                        .HasColumnType("integer");

                    b.Property<string>("TagLine")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("TeamId")
                        .HasColumnType("integer");

                    b.Property<string>("TeamPosition")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("TotalDamageDealtToChampions")
                        .HasColumnType("integer");

                    b.Property<int>("TurretKills")
                        .HasColumnType("integer");

                    b.Property<int>("TurretPlatesTaken")
                        .HasColumnType("integer");

                    b.Property<double>("VisionPerMinute")
                        .HasColumnType("double precision");

                    b.Property<int>("VisionScore")
                        .HasColumnType("integer");

                    b.Property<int>("VisionWardsBoughtInGame")
                        .HasColumnType("integer");

                    b.Property<int>("WardsKilled")
                        .HasColumnType("integer");

                    b.Property<int>("WardsPlaced")
                        .HasColumnType("integer");

                    b.Property<int?>("XpAt10")
                        .HasColumnType("integer");

                    b.Property<int?>("XpAt15")
                        .HasColumnType("integer");

                    b.HasKey("Id");

                    b.HasIndex("MatchId");

                    b.HasIndex("Puuid");

                    b.ToTable("matchParticipants");
                });

            modelBuilder.Entity("api.DbModels.MatchTeam", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<int>("Atakhans")
                        .HasColumnType("integer");

                    b.Property<int>("Barons")
                        .HasColumnType("integer");

                    b.Property<int>("Dragons")
                        .HasColumnType("integer");

                    b.Property<bool>("FirstBaron")
                        .HasColumnType("boolean");

                    b.Property<bool>("FirstBlood")
                        .HasColumnType("boolean");

                    b.Property<bool>("FirstDragon")
                        .HasColumnType("boolean");

                    b.Property<bool>("FirstTower")
                        .HasColumnType("boolean");

                    b.Property<int>("Grubs")
                        .HasColumnType("integer");

                    b.Property<int>("Heralds")
                        .HasColumnType("integer");

                    b.Property<int>("Inhibitors")
                        .HasColumnType("integer");

                    b.Property<bool>("IsWin")
                        .HasColumnType("boolean");

                    b.Property<int>("Kills")
                        .HasColumnType("integer");

                    b.Property<string>("MatchId")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<int>("TeamId")
                        .HasColumnType("integer");

                    b.Property<int?>("TeamfightsWon")
                        .HasColumnType("integer");

                    b.Property<int>("Towers")
                        .HasColumnType("integer");

                    b.HasKey("Id");

                    b.HasIndex("MatchId");

                    b.ToTable("matchTeams");
                });

            modelBuilder.Entity("api.DbModels.ParticipantFrame", b =>
                {
                    b.Property<Guid>("MatchParticipantId")
                        .HasColumnType("uuid");

                    b.Property<int>("Minute")
                        .HasColumnType("integer");

                    b.Property<int>("Cs")
                        .HasColumnType("integer");

                    b.Property<int>("CurrentGold")
                        .HasColumnType("integer");

                    b.Property<int>("Level")
                        .HasColumnType("integer");

                    b.Property<int>("TotalGold")
                        .HasColumnType("integer");

                    b.Property<int>("X")
                        .HasColumnType("integer");

                    b.Property<int>("Xp")
                        .HasColumnType("integer");

                    b.Property<int>("Y")
                        .HasColumnType("integer");

                    b.HasKey("MatchParticipantId", "Minute");

                    b.ToTable("participantFrames");
                });

            modelBuilder.Entity("api.DbModels.ParticipantItemPurchase", b =>
                {
                    b.Property<Guid>("MatchParticipantId")
                        .HasColumnType("uuid");

                    b.Property<int>("Order")
                        .HasColumnType("integer");

                    b.Property<int>("ItemId")
                        .HasColumnType("integer");

                    b.Property<long>("TimestampMs")
                        .HasColumnType("bigint");

                    b.HasKey("MatchParticipantId", "Order");

                    b.ToTable("participantItemPurchases");
                });

            modelBuilder.Entity("api.DbModels.ParticipantRunes", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid");

                    b.Property<Guid>("MatchParticipantId")
                        .HasColumnType("uuid");

                    b.Property<int>("PerkId")
                        .HasColumnType("integer");

                    b.Property<byte>("Slot")
                        .HasColumnType("smallint");

                    b.Property<int>("StyleId")
                        .HasColumnType("integer");

                    b.Property<int>("Var1")
                        .HasColumnType("integer");

                    b.Property<int>("Var2")
                        .HasColumnType("integer");

                    b.Property<int>("Var3")
                        .HasColumnType("integer");

                    b.HasKey("Id");

                    b.HasIndex("MatchParticipantId");

                    b.ToTable("participantRunes");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsBuildOrder", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("BuildOrders")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsItems", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("Items")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsRune", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("Runes")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsRunePage", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("RunePages")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsShard", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("StatsShards")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsSkillOrder", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("SkillOrders")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsSpells", b =>
                {
                    b.HasOne("api.DbModels.ChampionStatsInfo", "ChampionStatsInfo")
                        .WithMany("Spells")
                        .HasForeignKey("ChampionStatsInfoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ChampionStatsInfo");
                });

            modelBuilder.Entity("api.DbModels.MatchBan", b =>
                {
                    b.HasOne("api.DbModels.Match", "Match")
                        .WithMany("Bans")
                        .HasForeignKey("MatchId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Match");
                });

            modelBuilder.Entity("api.DbModels.MatchKillEvent", b =>
                {
                    b.HasOne("api.DbModels.Match", "Match")
                        .WithMany("KillEvents")
                        .HasForeignKey("MatchId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Match");
                });

            modelBuilder.Entity("api.DbModels.MatchObjectiveEvent", b =>
                {
                    b.HasOne("api.DbModels.Match", "Match")
                        .WithMany("ObjectiveEvents")
                        .HasForeignKey("MatchId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Match");
                });

            modelBuilder.Entity("api.DbModels.MatchParticipant", b =>
                {
                    b.HasOne("api.DbModels.Match", "Match")
                        .WithMany("Participants")
                        .HasForeignKey("MatchId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Match");
                });

            modelBuilder.Entity("api.DbModels.MatchTeam", b =>
                {
                    b.HasOne("api.DbModels.Match", "Match")
                        .WithMany("Teams")
                        .HasForeignKey("MatchId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Match");
                });

            modelBuilder.Entity("api.DbModels.ParticipantFrame", b =>
                {
                    b.HasOne("api.DbModels.MatchParticipant", "MatchParticipant")
                        .WithMany("Frames")
                        .HasForeignKey("MatchParticipantId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("MatchParticipant");
                });

            modelBuilder.Entity("api.DbModels.ParticipantItemPurchase", b =>
                {
                    b.HasOne("api.DbModels.MatchParticipant", "MatchParticipant")
                        .WithMany("ItemPurchases")
                        .HasForeignKey("MatchParticipantId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("MatchParticipant");
                });

            modelBuilder.Entity("api.DbModels.ParticipantRunes", b =>
                {
                    b.HasOne("api.DbModels.MatchParticipant", "MatchParticipant")
                        .WithMany("Runes")
                        .HasForeignKey("MatchParticipantId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("MatchParticipant");
                });

            modelBuilder.Entity("api.DbModels.ChampionStatsInfo", b =>
                {
                    b.Navigation("BuildOrders");

                    b.Navigation("Items");

                    b.Navigation("RunePages");

                    b.Navigation("Runes");

                    b.Navigation("SkillOrders");

                    b.Navigation("Spells");

                    b.Navigation("StatsShards");
                });

            modelBuilder.Entity("api.DbModels.Match", b =>
                {
                    b.Navigation("Bans");

                    b.Navigation("KillEvents");

                    b.Navigation("ObjectiveEvents");

                    b.Navigation("Participants");

                    b.Navigation("Teams");
                });

            modelBuilder.Entity("api.DbModels.MatchParticipant", b =>
                {
                    b.Navigation("Frames");

                    b.Navigation("ItemPurchases");

                    b.Navigation("Runes");
                });
#pragma warning restore 612, 618
        }
    }
}
