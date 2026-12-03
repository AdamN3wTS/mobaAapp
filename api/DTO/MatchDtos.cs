namespace Api.DTOs
{
    public class LanePlayerDto
    {
        public string Puuid { get; set; } = string.Empty;
        public string GameName { get; set; } = string.Empty;
        public string TagLine { get; set; } = string.Empty;
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public string TeamPosition { get; set; } = string.Empty;
        public int TeamId { get; set; }

        public int Level { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public double Kda { get; set; }
        public double DamagePerMinute { get; set; }
        public double GoldPerMinute { get; set; }
        public double CsPerMinute { get; set; }
        public int VisionScore { get; set; }
        public double VisionPerMinute { get; set; }
        public int LaneCsAt10 { get; set; }
        public int? CsAt10 { get; set; }
        public int? GoldAt10 { get; set; }
        public int? XpAt10 { get; set; }
        public int? DeathsToGanks { get; set; }
        public int? GankKills { get; set; }
        public int? RoamCount { get; set; }
        public int? MinutesOnLane { get; set; }
    }

    public class LaneComparisonDto
    {
        public LanePlayerDto Player { get; set; } = new();
        public LanePlayerDto? Opponent { get; set; }
    }

    public class TeamStatsDto
    {
        public int TeamId { get; set; }
        public bool IsWin { get; set; }

        public int Gold { get; set; }
        public int Damage { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public double Kda { get; set; }
        public int VisionScore { get; set; }

        public int Dragons { get; set; }
        public int Barons { get; set; }
        public int Heralds { get; set; }
        public int Grubs { get; set; }
        public int Atakhans { get; set; }
        public int Towers { get; set; }
        public int Inhibitors { get; set; }

        public bool FirstBlood { get; set; }
        public bool FirstTower { get; set; }
        public bool FirstDragon { get; set; }
        public bool FirstBaron { get; set; }
        public int? TeamfightsWon { get; set; }
    }

    public class GoldDiffPointDto
    {
        public int Minute { get; set; }
        public int BlueGold { get; set; }  
        public int RedGold { get; set; }    
        public int Diff { get; set; }       
    }

    public class ObjectiveEventDto
    {
        public string Type { get; set; } = string.Empty;
        public string? SubType { get; set; }
        public int TeamId { get; set; }
        public string? LaneType { get; set; }
        public long TimestampMs { get; set; }
    }

    public class MatchTimelineDto
    {
        public bool HasTimeline { get; set; }
        public int DurationSeconds { get; set; }
        public List<GoldDiffPointDto> GoldDiff { get; set; } = new();
        public List<ObjectiveEventDto> Objectives { get; set; } = new();
    }

    public class ItemPurchaseDto
    {
        public int ItemId { get; set; }
        public long TimestampMs { get; set; }
    }

    public class ParticipantGoldFrameDto
    {
        public int Minute { get; set; }
        public int TotalGold { get; set; }
        public int CurrentGold { get; set; }
    }

    public class GoldBreakdownDto
    {
        public int Kills { get; set; }
        public int Structures { get; set; }
        public int Baron { get; set; }
        public int Farm { get; set; }
        public int Passive { get; set; }
        public int Total { get; set; }
    }

    public class MatchParticipantDetailDto
    {
        public int ParticipantNumber { get; set; }
        public string Puuid { get; set; } = string.Empty;
        public string GameName { get; set; } = string.Empty;
        public string TagLine { get; set; } = string.Empty;
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public string TeamPosition { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public bool IsWin { get; set; }

        public int Level { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public int Cs { get; set; }
        public int Gold { get; set; }
        public int Damage { get; set; }
        public int VisionScore { get; set; }
        public int WardsPlaced { get; set; }
        public int WardsKilled { get; set; }
        public int ControlWards { get; set; }
        public int TurretKills { get; set; }
        public double KillParticipation { get; set; }   

        public int Spell1Id { get; set; }
        public int Spell2Id { get; set; }
        public int KeystoneId { get; set; }
        public int SubStyleId { get; set; }
        public List<int> ItemIds { get; set; } = new();

        public string? SkillOrder { get; set; }
        public List<ItemPurchaseDto> ItemPurchases { get; set; } = new();
        public int? CsAt10 { get; set; }
        public int? GoldAt10 { get; set; }
        public int? XpAt10 { get; set; }
        public int? CsAt15 { get; set; }
        public int? GoldAt15 { get; set; }
        public int? XpAt15 { get; set; }
        public int? DeathsToGanks { get; set; }
        public int? GankKills { get; set; }
        public int? RoamCount { get; set; }
        public int? MinutesOnLane { get; set; }
        public List<ParticipantGoldFrameDto> GoldFrames { get; set; } = new();
        public GoldBreakdownDto? GoldBreakdown { get; set; }
    }

    public class KillEventDto
    {
        public long TimestampMs { get; set; }
        public int KillerId { get; set; }
        public int VictimId { get; set; }
        public List<int> AssistIds { get; set; } = new();
        public int X { get; set; }
        public int Y { get; set; }
        public int Bounty { get; set; }
        public int ShutdownBounty { get; set; }
    }

    public class TeamfightDto
    {
        public long StartMs { get; set; }
        public long EndMs { get; set; }
        public int BlueKills { get; set; }
        public int RedKills { get; set; }
        public int? WinnerTeamId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class MatchDetailsDto
    {
        public string MatchId { get; set; } = string.Empty;
        public int QueueId { get; set; }
        public string Patch { get; set; } = string.Empty;
        public int DurationSeconds { get; set; }
        public DateTime PlayedAt { get; set; }
        public bool HasTimeline { get; set; }
        public List<MatchParticipantDetailDto> Participants { get; set; } = new();
        public List<KillEventDto> Kills { get; set; } = new();
        public List<TeamfightDto> Teamfights { get; set; } = new();
    }
}
