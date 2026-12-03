using api.DbModels;

namespace api.Helpers;

public class GoldBreakdownInfo
{
    public int Kills { get; set; }
    public int Structures { get; set; }
    public int Baron { get; set; }
    public int Farm { get; set; }
    public int Passive { get; set; }
    public int Total { get; set; }
}

public static class GoldBreakdown
{
    private const int TowerGold = 275;
    private const int PlateGold = 125;
    private const int BaronGold = 300;
    private const int LaneMinionGold = 21;
    private const int JungleMinionGold = 30;

    public static GoldBreakdownInfo Calculate(MatchParticipant p, IEnumerable<MatchKillEvent> kills, int teamBarons)
    {
        var killGold = kills
            .Where(k => k.KillerId == p.ParticipantNumber && p.ParticipantNumber > 0)
            .Sum(k => k.Bounty + k.ShutdownBounty);

        var structures = p.TurretKills * TowerGold + p.TurretPlatesTaken * PlateGold;
        var baron = teamBarons * BaronGold;

        var farm = p.LaneMinions != null && p.JungleMinions != null
            ? p.LaneMinions.Value * LaneMinionGold + p.JungleMinions.Value * JungleMinionGold
            : p.Cs * (p.TeamPosition == "JUNGLE" ? JungleMinionGold : LaneMinionGold);

        var total = p.GoldEarned;
        var known = killGold + structures + baron;
        if (known + farm > total) farm = Math.Max(total - known, 0);

        return new GoldBreakdownInfo
        {
            Kills = killGold,
            Structures = structures,
            Baron = baron,
            Farm = farm,
            Passive = Math.Max(total - known - farm, 0),
            Total = total
        };
    }
}
