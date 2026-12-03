using api.DbModels;
using api.Models.Match;

namespace api.Helpers;

public static class MatchMapper
{
    public static Match ToEntity(MatchDto dto, bool isCrawled) => new()
    {
        MatchId = dto.Metadata.MatchId,
        QueueId = dto.Info.QueueId,
        IsCrawled = isCrawled,
        Patch = string.Join('.', dto.Info.GameVersion.Split('.').Take(2)),
        DurationSeconds = dto.Info.GameDuration,
        PlayedAt = DateTimeOffset.FromUnixTimeMilliseconds(dto.Info.GameCreation).UtcDateTime,
        Bans = dto.Info.Teams
            .SelectMany(t => t.Bans.Select(b => new MatchBan
            {
                TeamId = t.TeamId,
                ChampionId = b.ChampionId
            }))
            .Where(b => b.ChampionId != -1)   
            .ToList(),
        Participants = dto.Info.Participants.Select(ToParticipant).ToList(),
        Teams = dto.Info.Teams.Select(ToTeam).ToList()
    };

    private static MatchTeam ToTeam(MatchTeamDto t)
    {
        var o = t.Objectives ?? new ObjectivesDto();
        return new MatchTeam
        {
            TeamId = t.TeamId,
            IsWin = t.Win,
            Kills = o.Champion?.Kills ?? 0,
            Dragons = o.Dragon?.Kills ?? 0,
            Barons = o.Baron?.Kills ?? 0,
            Heralds = o.RiftHerald?.Kills ?? 0,
            Grubs = o.Horde?.Kills ?? 0,
            Atakhans = o.Atakhan?.Kills ?? 0,
            Towers = o.Tower?.Kills ?? 0,
            Inhibitors = o.Inhibitor?.Kills ?? 0,
            FirstBlood = o.Champion?.First ?? false,
            FirstTower = o.Tower?.First ?? false,
            FirstDragon = o.Dragon?.First ?? false,
            FirstBaron = o.Baron?.First ?? false
        };
    }

    private static MatchParticipant ToParticipant(MatchParticipantDto p)
    {
        var participant = new MatchParticipant
        {
            Puuid = p.Puuid,
            ParticipantNumber = p.ParticipantId,
            GameName = p.RiotIdGameName,
            TagLine = p.RiotIdTagline,
            ChampionId = p.ChampionId,
            ChampionName = p.ChampionName,
            TeamPosition = p.TeamPosition,
            TeamId = p.TeamId,
            IsWin = p.Win,
            Level = p.ChampLevel,
            Kills = p.Kills,
            Deaths = p.Deaths,
            Assists = p.Assists,
            Cs = p.TotalMinionsKilled + p.NeutralMinionsKilled,
            LaneMinions = p.TotalMinionsKilled,
            JungleMinions = p.NeutralMinionsKilled,
            Spell1Id = p.Summoner1Id,
            Spell2Id = p.Summoner2Id,
            ItemIds = new[] { p.Item0, p.Item1, p.Item2, p.Item3, p.Item4, p.Item5, p.Item6 }
                .Where(id => id != 0)
                .ToList(),

            GoldEarned = p.GoldEarned,
            TotalDamageDealtToChampions = p.TotalDamageDealtToChampions,
            VisionScore = p.VisionScore,
            WardsPlaced = p.WardsPlaced,
            WardsKilled = p.WardsKilled,
            DetectorWardsPlaced = p.DetectorWardsPlaced,
            VisionWardsBoughtInGame = p.VisionWardsBoughtInGame,
            TurretKills = p.TurretKills,
            InhibitorKills = p.InhibitorKills,

            TurretPlatesTaken = p.Challenges?.TurretPlatesTaken ?? 0,
            LaneCsAt10 = p.Challenges?.LaneMinionsFirst10Minutes ?? 0,
            DamagePerMinute = p.Challenges?.DamagePerMinute ?? 0,
            GoldPerMinute = p.Challenges?.GoldPerMinute ?? 0,
            VisionPerMinute = p.Challenges?.VisionScorePerMinute ?? 0,
            EarlyRoamKills = p.Challenges?.KillsOnOtherLanesEarlyJungleAsLaner ?? 0,
            EarlyGankKills = p.Challenges?.KillsOnLanersEarlyJungleAsJungler ?? 0
        };

        MapPerks(participant, p.Perks);
        return participant;
    }

    private static void MapPerks(MatchParticipant p, PerksDto? perks)
    {
        if (perks == null) return;

        p.OffensePerk = perks.StatPerks?.Offense ?? 0;
        p.FlexPerk    = perks.StatPerks?.Flex ?? 0;
        p.DefensePerk = perks.StatPerks?.Defense ?? 0;

        var primary = perks.Styles?.FirstOrDefault(s => s.Description == "primaryStyle");
        var sub     = perks.Styles?.FirstOrDefault(s => s.Description == "subStyle");
        if (primary == null || sub == null || primary.Selections.Count == 0)
            return;

        p.PrimaryStyleId = primary.Style;
        p.SubStyleId     = sub.Style;
        p.KeystoneId     = primary.Selections[0].Perk;

        byte slot = 0;
        foreach (var (styleId, sel) in primary.Selections.Select(s => (primary.Style, s))
                                      .Concat(sub.Selections.Select(s => (sub.Style, s))))
        {
            p.Runes.Add(new ParticipantRunes
            {
                Slot = slot++,
                StyleId = styleId,
                PerkId = sel.Perk,
                Var1 = sel.Var1,
                Var2 = sel.Var2,
                Var3 = sel.Var3
            });
        }
    }
}