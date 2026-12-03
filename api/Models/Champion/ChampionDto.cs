using System;

namespace api.Models.Champion;

public class ChampionDto
{
    public int ChampionId { get; set; }
    public string ChampionName { get; set; } = null!;
    public string Patch { get; set; } = null!;             
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
    public double BanRate { get; set; }
    public string TeamPosition { get; set; } = null!;
    public List<ChampionSpellsDto> Spells { get; set; } = new();
    public List<ChampionItemDto> Items { get; set; } = new();
    public List<ChampionRunePageDto> RunePages { get; set; } = new();
    public List<ChampionRuneDto> Runes { get; set; } = new();
    public List<ChampionShardDto> Shards { get; set; } = new();
    public List<ChampionSkillOrderDto> SkillOrders { get; set; } = new();
    public List<ChampionBuildOrderDto> BuildOrders { get; set; } = new();
    public ChampionTrendDto Trend { get; set; } = new();     
}


public class ChampionTrendDto
{
    public string CurrentPatch { get; set; } = "";
    public List<ChampionTrendPointDto> CurrentPatchHistory { get; set; } = new();
    public List<ChampionTrendPointDto> PreviousPatches { get; set; } = new();
}

public class ChampionTrendPointDto
{
    public string Patch { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
    public double BanRate { get; set; }
}


public class ChampionRunePageDto
{
    public int KeystoneId { get; set; }
    public int PrimaryStyleId { get; set; }
    public int SubStyleId { get; set; }
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
}

public class ChampionRuneDto
{
    public int PerkId { get; set; }
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
}

public class ChampionShardDto
{
    public int OffensePerk { get; set; }
    public int FlexPerk { get; set; }
    public int DefensePerk { get; set; }
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
}

public class ChampionSkillOrderDto
{
    public string SkillOrder { get; set; } = null!;
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
}

public class ChampionBuildOrderDto
{
    public int Item1 { get; set; }
    public int Item2 { get; set; }
    public int Item3 { get; set; }
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
}

public class ChampionSpellsDto
{
    public int Spell1Id { get; set; }
    public int Spell2Id { get; set; }
    public double PickRate { get; set; }
}

public class ChampionItemDto
{
    public int ItemId { get; set; }
    public int Games { get; set; }
    public double WinRate { get; set; }
    public double PickRate { get; set; }
}

public class ChampionPositionDto
{
    public string TeamPosition { get; set; } = null!;
    public int Games { get; set; }
}