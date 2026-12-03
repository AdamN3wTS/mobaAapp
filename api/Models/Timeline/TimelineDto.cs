namespace api.Models.Timeline;

public class TimelineDto
{
    public TimelineMetadataDto Metadata { get; set; } = new();
    public TimelineInfoDto Info { get; set; } = new();
}

public class TimelineMetadataDto
{
    public string MatchId { get; set; } = string.Empty;
    public List<string> Participants { get; set; } = new();
}

public class TimelineInfoDto
{
    public long FrameInterval { get; set; }
    public List<TimelineParticipantDto> Participants { get; set; } = new();
    public List<FrameDto> Frames { get; set; } = new();
}

public class TimelineParticipantDto
{
    public int ParticipantId { get; set; }
    public string Puuid { get; set; } = string.Empty;
}

public class FrameDto
{
    public long Timestamp { get; set; }
    public Dictionary<string, ParticipantFrameDto> ParticipantFrames { get; set; } = new();
    public List<EventDto> Events { get; set; } = new();
}

public class ParticipantFrameDto
{
    public int ParticipantId { get; set; }
    public int TotalGold { get; set; }
    public int CurrentGold { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int MinionsKilled { get; set; }
    public int JungleMinionsKilled { get; set; }
    public PositionDto? Position { get; set; }
}

public class PositionDto
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class EventDto
{
    public string Type { get; set; } = string.Empty;
    public long Timestamp { get; set; }
    public int ParticipantId { get; set; }

    public int ItemId { get; set; }
    public int BeforeId { get; set; }
    public int AfterId { get; set; }

    public int SkillSlot { get; set; }
    public string? LevelUpType { get; set; }   

    public int KillerId { get; set; }
    public int VictimId { get; set; }
    public List<int>? AssistingParticipantIds { get; set; }
    public PositionDto? Position { get; set; }
    public int Bounty { get; set; }
    public int ShutdownBounty { get; set; }

    public string? MonsterType { get; set; }
    public string? MonsterSubType { get; set; }
    public string? BuildingType { get; set; }
    public string? TowerType { get; set; }
    public string? LaneType { get; set; }
    public string? Name { get; set; }          
    public int KillerTeamId { get; set; }
    public int TeamId { get; set; }
}
