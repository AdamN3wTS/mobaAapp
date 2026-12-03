namespace api.DbModels;

public class MatchTeam
{
    public Guid Id { get; set; }

    public string MatchId { get; set; } = null!;
    public Match Match { get; set; } = null!;

    public int TeamId { get; set; }
    public bool IsWin { get; set; }

    public int Kills { get; set; }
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
