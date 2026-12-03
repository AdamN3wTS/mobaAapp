using System.ComponentModel.DataAnnotations.Schema;

namespace api.DbModels;

public class MatchParticipant
{
    public Guid Id { get; set; }

    public string MatchId { get; set; } = null!;
    public Match Match { get; set; } = null!;

    public string Puuid { get; set; } = null!;
    public string GameName { get; set; } = null!;
    public string TagLine { get; set; } = null!;

    public int ChampionId { get; set; }
    public string ChampionName { get; set; } = null!;
    public string TeamPosition { get; set; } = null!;
    public int TeamId { get; set; }
    public bool IsWin { get; set; }

    public int Level { get; set; }
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    public int Cs { get; set; }
    public int? LaneMinions { get; set; }
    public int? JungleMinions { get; set; }                    

    public int Spell1Id { get; set; }              
    public int Spell2Id { get; set; }
    public List<int> ItemIds { get; set; } = new(); 
    public int PrimaryStyleId { get; set; }
    public int SubStyleId { get; set; }
    public int KeystoneId { get; set; }

    public int OffensePerk { get; set; }
    public int FlexPerk { get; set; }
    public int DefensePerk { get; set; }

    public List<ParticipantRunes> Runes { get; set; } = new();

    public int GoldEarned {get;set;} = 0;
    public int TotalDamageDealtToChampions {get;set;} = 0;
    public int VisionScore {get;set;} = 0;
    public int WardsPlaced {get;set;} = 0;
    public int WardsKilled {get;set;} = 0;
    public int DetectorWardsPlaced {get;set;} = 0;
    public int VisionWardsBoughtInGame {get;set;} = 0;
    public int TurretKills {get;set;} = 0;
    public int InhibitorKills {get;set;} = 0;

    public int TurretPlatesTaken { get; set; }
    public int LaneCsAt10 { get; set; }
    public double DamagePerMinute { get; set; }
    public double GoldPerMinute { get; set; }
    public double VisionPerMinute { get; set; }
    public int EarlyRoamKills { get; set; }   
    public int EarlyGankKills { get; set; }   

    public int ParticipantNumber { get; set; }

    public int? CsAt10 { get; set; }
    public int? GoldAt10 { get; set; }
    public int? XpAt10 { get; set; }
    public int? CsAt15 { get; set; }
    public int? GoldAt15 { get; set; }
    public int? XpAt15 { get; set; }
    public string? SkillOrder { get; set; }

    public int? DeathsToGanks { get; set; }
    public int? GankKills { get; set; }
    public int? RoamCount { get; set; }
    public int? MinutesOnLane { get; set; }
    public List<ParticipantItemPurchase> ItemPurchases { get; set; } = new();
    public List<ParticipantFrame> Frames { get; set; } = new();

}

