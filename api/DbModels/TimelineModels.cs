namespace api.DbModels;

public class ParticipantItemPurchase
{
    public Guid MatchParticipantId { get; set; }
    public MatchParticipant MatchParticipant { get; set; } = null!;

    public int Order { get; set; }
    public int ItemId { get; set; }
    public long TimestampMs { get; set; }
}

public class ParticipantFrame
{
    public Guid MatchParticipantId { get; set; }
    public MatchParticipant MatchParticipant { get; set; } = null!;

    public int Minute { get; set; }
    public int TotalGold { get; set; }
    public int CurrentGold { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int Cs { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
}

public class MatchObjectiveEvent
{
    public Guid Id { get; set; }
    public string MatchId { get; set; } = null!;
    public Match Match { get; set; } = null!;

   
    public string Type { get; set; } = null!;
    public string? SubType { get; set; }
    public int TeamId { get; set; }
    public string? LaneType { get; set; }
    public long TimestampMs { get; set; }
}

public class MatchKillEvent
{
    public Guid Id { get; set; }
    public string MatchId { get; set; } = null!;
    public Match Match { get; set; } = null!;

    public long TimestampMs { get; set; }
    public int KillerId { get; set; }
    public int VictimId { get; set; }
    public List<int> AssistIds { get; set; } = new();
    public int X { get; set; }
    public int Y { get; set; }
    public int Bounty { get; set; }
    public int ShutdownBounty { get; set; }
}
