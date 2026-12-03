using System;
using System.Text.Json.Serialization;

namespace api.Models.Match;
public class MatchDto
{
    public MatchMetadataDto Metadata { get; set; } = null!;
    public MatchInfoDto Info { get; set; } = null!;
}

public class MatchMetadataDto
{
    public string MatchId { get; set; } = null!;
}

public class MatchInfoDto
{
    public long GameCreation { get; set; }      
    public int GameDuration { get; set; }       
    public string GameVersion { get; set; } = null!;
    public int QueueId { get; set; }
    public List<MatchParticipantDto> Participants { get; set; } = new();
    public List<MatchTeamDto> Teams { get; set; } = new();
}

public class MatchParticipantDto
{
    public int ParticipantId { get; set; }
    public string Puuid { get; set; } = null!;
    public string RiotIdGameName { get; set; } = null!;
    public string RiotIdTagline { get; set; } = null!;

    public int ChampionId { get; set; }
    public string ChampionName { get; set; } = null!;
    public string TeamPosition { get; set; } = null!;
    public int TeamId { get; set; }
    public bool Win { get; set; }

    public int ChampLevel { get; set; }
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    public int TotalMinionsKilled { get; set; }
    public int NeutralMinionsKilled { get; set; }

    public int Summoner1Id { get; set; }
    public int Summoner2Id { get; set; }

    public int Item0 { get; set; }
    public int Item1 { get; set; }
    public int Item2 { get; set; }
    public int Item3 { get; set; }
    public int Item4 { get; set; }
    public int Item5 { get; set; }
    public int Item6 { get; set; }
    public int GoldEarned {get;set;} = 0;
    public int TotalDamageDealtToChampions {get;set;} = 0;
    public int VisionScore {get;set;} = 0;
    public int WardsPlaced {get;set;} = 0;
    public int WardsKilled {get;set;} = 0;
    public int DetectorWardsPlaced {get;set;} = 0;
    public int VisionWardsBoughtInGame {get;set;} = 0;
    public int TurretKills {get;set;} = 0;
    public int InhibitorKills {get;set;} = 0;
    public bool GameEndedInEarlySurrender { get; set; }
    [JsonPropertyName("perks")]
    public PerksDto Perks { get; set; } = new();
    public ChallengesDto? Challenges { get; set; } = new();
}

public class ChallengesDto
{
    public double? DamagePerMinute { get; set; }
    public double? GoldPerMinute { get; set; }
    public double? Kda { get; set; }
    public double? VisionScorePerMinute { get; set; }
    public int? LaneMinionsFirst10Minutes { get; set; }
    public int? TurretPlatesTaken { get; set; }
    public int? ControlWardsPlaced { get; set; }
    public int? KillsOnOtherLanesEarlyJungleAsLaner { get; set; }
    public int? KillsOnLanersEarlyJungleAsJungler { get; set; }
}

public class MatchTeamDto
{
    public int TeamId { get; set; }
    public bool Win { get; set; }
    public List<MatchBanDto> Bans { get; set; } = new();
    public ObjectivesDto? Objectives { get; set; } = new();
}

public class ObjectiveDto
{
    public bool First { get; set; }
    public int Kills { get; set; }
}

public class ObjectivesDto
{
    public ObjectiveDto? Baron { get; set; } = new();
    public ObjectiveDto? Champion { get; set; } = new();
    public ObjectiveDto? Dragon { get; set; } = new();
    public ObjectiveDto? Horde { get; set; } = new();
    public ObjectiveDto? Inhibitor { get; set; } = new();
    public ObjectiveDto? RiftHerald { get; set; } = new();
    public ObjectiveDto? Tower { get; set; } = new();
    public ObjectiveDto? Atakhan { get; set; } = new();
}

public class MatchBanDto
{
    public int ChampionId { get; set; }
    public int PickTurn { get; set; }
}
