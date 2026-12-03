using System.Text;
using api.DbModels;
using api.Models.Timeline;

namespace api.Helpers;

public static class TimelineMapper
{
    private const string Skills = "QWER";

    public static void Apply(Match match, TimelineDto timeline)
    {
        var info = timeline.Info;

        var byNumber = match.Participants
            .Where(p => p.ParticipantNumber > 0)
            .ToDictionary(p => p.ParticipantNumber);
        if (byNumber.Count < match.Participants.Count)
        {
            var byPuuid = match.Participants.ToDictionary(p => p.Puuid);
            byNumber = info.Participants
                .Where(tp => byPuuid.ContainsKey(tp.Puuid))
                .ToDictionary(tp => tp.ParticipantId, tp => byPuuid[tp.Puuid]);
            foreach (var (id, p) in byNumber) p.ParticipantNumber = id;
        }

        var frames = byNumber.Values.ToDictionary(p => p, _ => new Dictionary<int, ParticipantFrame>());
        var skills = byNumber.Values.ToDictionary(p => p, _ => new StringBuilder());
        var purchases = byNumber.Values.ToDictionary(p => p, _ => new List<ParticipantItemPurchase>());

        foreach (var frame in info.Frames)
        {
            var minute = (int)(frame.Timestamp / 60000);

            foreach (var (key, pf) in frame.ParticipantFrames)
            {
                if (!int.TryParse(key, out var id) || !byNumber.TryGetValue(id, out var participant)) continue;

                var cs = pf.MinionsKilled + pf.JungleMinionsKilled;
                frames[participant][minute] = new ParticipantFrame
                {
                    Minute = minute,
                    TotalGold = pf.TotalGold,
                    CurrentGold = pf.CurrentGold,
                    Xp = pf.Xp,
                    Level = pf.Level,
                    Cs = cs,
                    X = pf.Position?.X ?? 0,
                    Y = pf.Position?.Y ?? 0
                };

                if (minute == 10)
                {
                    participant.CsAt10 = cs;
                    participant.GoldAt10 = pf.TotalGold;
                    participant.XpAt10 = pf.Xp;
                }
                else if (minute == 15)
                {
                    participant.CsAt15 = cs;
                    participant.GoldAt15 = pf.TotalGold;
                    participant.XpAt15 = pf.Xp;
                }
            }

            foreach (var e in frame.Events)
                ApplyEvent(match, e, byNumber, skills, purchases);
        }

        foreach (var p in byNumber.Values)
        {
            p.Frames = frames[p].Values.OrderBy(f => f.Minute).ToList();
            p.SkillOrder = skills[p].Length > 0 ? skills[p].ToString() : null;

            var order = 0;
            foreach (var purchase in purchases[p]) purchase.Order = order++;
            p.ItemPurchases = purchases[p];
        }

        ApplyHeuristics(match, byNumber);
        match.HasTimeline = true;
    }

    private const long EarlyGameMs = 14 * 60_000;

    private static void ApplyHeuristics(Match match, Dictionary<int, MatchParticipant> byNumber)
    {
        var lanes = byNumber.ToDictionary(kv => kv.Key, kv => MapZones.LaneOf(kv.Value.TeamPosition));
        var junglerByTeam = byNumber
            .Where(kv => kv.Value.TeamPosition == "JUNGLE")
            .GroupBy(kv => kv.Value.TeamId)
            .ToDictionary(g => g.Key, g => g.First().Key);

        foreach (var (id, p) in byNumber)
        {
            var lane = lanes[id];
            p.DeathsToGanks = lane != null ? 0 : null;
            p.RoamCount = lane != null ? 0 : null;
            p.GankKills = p.TeamPosition == "JUNGLE" ? 0 : null;
            p.MinutesOnLane = lane != null
                ? p.Frames.Count(f => f.Minute >= 2 && f.Minute <= 14 && MapZones.GetZone(f.X, f.Y) == lane)
                : null;
        }

        foreach (var kill in match.KillEvents.Where(k => k.TimestampMs < EarlyGameMs))
        {
            var zone = MapZones.GetZone(kill.X, kill.Y);

            if (byNumber.TryGetValue(kill.KillerId, out var killer)
                && byNumber.TryGetValue(kill.VictimId, out var victim)
                && lanes[kill.VictimId] is { } victimLane
                && zone == victimLane
                && junglerByTeam.TryGetValue(killer.TeamId, out var jgId)
                && (kill.KillerId == jgId || kill.AssistIds.Contains(jgId)))
            {
                victim.DeathsToGanks++;
                byNumber[jgId].GankKills++;
            }

            if (!MapZones.IsLane(zone)) continue;
            foreach (var id in kill.AssistIds.Append(kill.KillerId).Distinct())
            {
                if (byNumber.TryGetValue(id, out var p) && lanes[id] is { } ownLane && ownLane != zone)
                    p.RoamCount++;
            }
        }

        if (match.Teams.Count > 0)
        {
            var teamOf = byNumber.ToDictionary(kv => kv.Key, kv => kv.Value.TeamId);
            var fights = Teamfights.Detect(match.KillEvents, teamOf);
            foreach (var team in match.Teams)
                team.TeamfightsWon = fights.Count(f => f.WinnerTeamId == team.TeamId);
        }
    }

    private static void ApplyEvent(
        Match match,
        EventDto e,
        Dictionary<int, MatchParticipant> byNumber,
        Dictionary<MatchParticipant, StringBuilder> skills,
        Dictionary<MatchParticipant, List<ParticipantItemPurchase>> purchases)
    {
        switch (e.Type)
        {
            case "SKILL_LEVEL_UP":
                if (e.LevelUpType == "EVOLVE") break;
                if (e.SkillSlot is >= 1 and <= 4 && byNumber.TryGetValue(e.ParticipantId, out var sp))
                    skills[sp].Append(Skills[e.SkillSlot - 1]);
                break;

            case "ITEM_PURCHASED":
                if (byNumber.TryGetValue(e.ParticipantId, out var bp))
                    purchases[bp].Add(new ParticipantItemPurchase { ItemId = e.ItemId, TimestampMs = e.Timestamp });
                break;

            case "ITEM_UNDO":
                if (e.BeforeId != 0 && byNumber.TryGetValue(e.ParticipantId, out var up))
                {
                    var list = purchases[up];
                    var idx = list.FindLastIndex(x => x.ItemId == e.BeforeId);
                    if (idx >= 0) list.RemoveAt(idx);
                }
                break;

            case "ELITE_MONSTER_KILL":
                match.ObjectiveEvents.Add(new MatchObjectiveEvent
                {
                    Type = e.MonsterType ?? "UNKNOWN",
                    SubType = e.MonsterSubType,
                    TeamId = e.KillerTeamId,
                    TimestampMs = e.Timestamp
                });
                break;

            case "BUILDING_KILL":
                match.ObjectiveEvents.Add(new MatchObjectiveEvent
                {
                    Type = e.BuildingType ?? "UNKNOWN",
                    SubType = e.TowerType,
                    TeamId = e.TeamId == 100 ? 200 : 100,
                    LaneType = e.LaneType,
                    TimestampMs = e.Timestamp
                });
                break;

            case "DRAGON_SOUL_GIVEN":
                match.ObjectiveEvents.Add(new MatchObjectiveEvent
                {
                    Type = "DRAGON_SOUL",
                    SubType = e.Name,
                    TeamId = e.TeamId,
                    TimestampMs = e.Timestamp
                });
                break;

            case "CHAMPION_KILL":
                match.KillEvents.Add(new MatchKillEvent
                {
                    TimestampMs = e.Timestamp,
                    KillerId = e.KillerId,
                    VictimId = e.VictimId,
                    AssistIds = e.AssistingParticipantIds ?? new(),
                    X = e.Position?.X ?? 0,
                    Y = e.Position?.Y ?? 0,
                    Bounty = e.Bounty,
                    ShutdownBounty = e.ShutdownBounty
                });
                break;
        }
    }
}
