using System;
using api.DbModels;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<CrawlPlayer> crawlPlayers {get;set;}
    public DbSet<Match> matches {get;set;}
    public DbSet<MatchParticipant> matchParticipants {get;set;}
    public DbSet<MatchBan> matchBans {get;set;}
    public DbSet<MatchTeam> matchTeams {get;set;}
    public DbSet<KnownPlayer> knownPlayers {get;set;}
    public DbSet<ParticipantItemPurchase> participantItemPurchases {get;set;}
    public DbSet<ParticipantFrame> participantFrames {get;set;}
    public DbSet<MatchObjectiveEvent> matchObjectiveEvents {get;set;}
    public DbSet<MatchKillEvent> matchKillEvents {get;set;}
    public DbSet<ChampionStatsInfo> championStatsInfos {get;set;}
    public DbSet<ChampionStatsItems> championStatsItems {get;set;}

    public DbSet<ChampionStatsSpells> championStatsSpells {get;set;}
    public DbSet<ChampionStatsSkillOrder> championStatsSkillOrders {get;set;}
    public DbSet<ChampionStatsBuildOrder> championStatsBuildOrders {get;set;}
    public DbSet<ParticipantRunes> participantRunes {get;set;}
    public List<ChampionStatsRunePage> RunePages { get; set; } = new();
    public List<ChampionStatsRune> Runes { get; set; } = new();
    public List<ChampionStatsShard> Shards { get; set; } = new();





    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<CrawlPlayer>(p=>p.HasKey(p=>p.Puuid));

        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.Entity<MatchParticipant>().HasIndex(p => p.Puuid);

        modelBuilder.Entity<KnownPlayer>(e =>
        {
            e.HasKey(p => p.Puuid);
            e.HasIndex(p => p.NameLower).HasOperators("text_pattern_ops");
        });
        modelBuilder.Entity<MatchParticipant>()
        .HasOne(p=>p.Match)
        .WithMany(o=>o.Participants)
        .HasForeignKey(p=>p.MatchId)
        .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MatchBan>()
        .HasOne(p=>p.Match)
        .WithMany(o=>o.Bans)
        .HasForeignKey(p=>p.MatchId)
        .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MatchTeam>()
        .HasOne(p=>p.Match)
        .WithMany(o=>o.Teams)
        .HasForeignKey(p=>p.MatchId)
        .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ParticipantItemPurchase>(e =>
        {
            e.HasKey(p => new { p.MatchParticipantId, p.Order });
            e.HasOne(p => p.MatchParticipant).WithMany(o => o.ItemPurchases)
             .HasForeignKey(p => p.MatchParticipantId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ParticipantFrame>(e =>
        {
            e.HasKey(p => new { p.MatchParticipantId, p.Minute });
            e.HasOne(p => p.MatchParticipant).WithMany(o => o.Frames)
             .HasForeignKey(p => p.MatchParticipantId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<MatchObjectiveEvent>()
        .HasOne(p=>p.Match)
        .WithMany(o=>o.ObjectiveEvents)
        .HasForeignKey(p=>p.MatchId)
        .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MatchKillEvent>()
        .HasOne(p=>p.Match)
        .WithMany(o=>o.KillEvents)
        .HasForeignKey(p=>p.MatchId)
        .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ParticipantRunes>()
        .HasOne(p=>p.MatchParticipant)
        .WithMany(o=>o.Runes)
        .HasForeignKey(p=>p.MatchParticipantId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
