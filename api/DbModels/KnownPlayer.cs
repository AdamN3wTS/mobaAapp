namespace api.DbModels;

public class KnownPlayer
{
    public string Puuid { get; set; } = null!;
    public string GameName { get; set; } = null!;
    public string TagLine { get; set; } = null!;
    public string NameLower { get; set; } = null!;
    public string TagLower { get; set; } = null!;
    public int ChampionId { get; set; }
    public string ChampionName { get; set; } = null!;
    public int Games { get; set; }
    public DateTime LastPlayedAt { get; set; }
}
