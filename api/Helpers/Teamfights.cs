using api.DbModels;

namespace api.Helpers;

public class TeamfightInfo
{
    public long StartMs { get; set; }
    public long EndMs { get; set; }
    public int BlueKills { get; set; }
    public int RedKills { get; set; }
    public int BlueParticipants { get; set; }
    public int RedParticipants { get; set; }
    public int? WinnerTeamId { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
}

public static class Teamfights
{
    private const long MaxGapMs = 15_000;
    private const int MinPerTeam = 3;

    public static List<TeamfightInfo> Detect(IEnumerable<MatchKillEvent> kills, IReadOnlyDictionary<int, int> teamOf)
    {
        var sorted = kills.OrderBy(k => k.TimestampMs).ToList();
        var groups = new List<List<MatchKillEvent>>();
        foreach (var k in sorted)
        {
            if (groups.Count > 0 && k.TimestampMs - groups[^1][^1].TimestampMs < MaxGapMs) groups[^1].Add(k);
            else groups.Add(new List<MatchKillEvent> { k });
        }

        var result = new List<TeamfightInfo>();
        foreach (var g in groups)
        {
            var involved = g
                .SelectMany(k => k.AssistIds.Append(k.KillerId).Append(k.VictimId))
                .Where(id => teamOf.ContainsKey(id))
                .Distinct()
                .ToList();
            var blue = involved.Count(id => teamOf[id] == 100);
            var red = involved.Count(id => teamOf[id] == 200);
            if (blue < MinPerTeam || red < MinPerTeam) continue;

            int KillTeam(MatchKillEvent k) =>
                teamOf.TryGetValue(k.KillerId, out var t) ? t
                : teamOf.TryGetValue(k.VictimId, out var v) ? (v == 100 ? 200 : 100) : 0;

            var blueKills = g.Count(k => KillTeam(k) == 100);
            var redKills = g.Count(k => KillTeam(k) == 200);

            result.Add(new TeamfightInfo
            {
                StartMs = g[0].TimestampMs,
                EndMs = g[^1].TimestampMs,
                BlueKills = blueKills,
                RedKills = redKills,
                BlueParticipants = blue,
                RedParticipants = red,
                WinnerTeamId = blueKills > redKills ? 100 : redKills > blueKills ? 200 : null,
                X = (int)g.Average(k => k.X),
                Y = (int)g.Average(k => k.Y)
            });
        }
        return result;
    }
}
