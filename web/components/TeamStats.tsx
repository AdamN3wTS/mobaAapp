'use client';

import { objectiveIcon } from '@/lib/objectives';
import type { TeamStats as TeamStatsData } from '@/types/match';

const OBJECTIVES: {
  key: keyof TeamStatsData;
  label: string;
  icon: (teamId: number) => string;
  first?: keyof TeamStatsData;
}[] = [
  { key: 'towers', label: 'Wieże', icon: objectiveIcon.tower, first: 'firstTower' },
  { key: 'inhibitors', label: 'Inhibitory', icon: objectiveIcon.inhibitor },
  { key: 'dragons', label: 'Smoki', icon: objectiveIcon.dragon, first: 'firstDragon' },
  { key: 'barons', label: 'Baron', icon: objectiveIcon.baron, first: 'firstBaron' },
  { key: 'heralds', label: 'Herold', icon: objectiveIcon.herald },
  { key: 'grubs', label: 'Larwy', icon: objectiveIcon.grubs },
  { key: 'atakhans', label: 'Atakhan', icon: objectiveIcon.atakhan },
];

const k = (n: number) => (n >= 1000 ? `${(n / 1000).toFixed(1)}k` : String(n));

function TeamColumn({ team, isMyTeam }: { team: TeamStatsData; isMyTeam: boolean }) {
  const color = isMyTeam ? 'text-blue-300' : 'text-red-300';
  return (
    <section className="space-y-2">
      <h4 className={`font-semibold ${color}`}>
        {isMyTeam ? 'Twoja drużyna' : 'Przeciwnicy'}{' '}
        <span className="text-xs font-normal text-neutral-400">{team.isWin ? '· Zwycięstwo' : '· Porażka'}</span>
      </h4>
      <div className="grid grid-cols-2 gap-x-4 gap-y-1 text-sm tabular-nums">
        <span className="text-neutral-400">K/D/A</span>
        <span>
          {team.kills}/{team.deaths}/{team.assists}
          {team.firstBlood && <span className="ml-1 text-xs text-amber-400" title="Pierwsza krew">FB</span>}
        </span>
        <span className="text-neutral-400">Złoto</span>
        <span>{k(team.gold)}</span>
        <span className="text-neutral-400">Obrażenia</span>
        <span>{k(team.damage)}</span>
        <span className="text-neutral-400">Wizja</span>
        <span>{team.visionScore}</span>
        {team.teamfightsWon != null && (
          <>
            <span className="text-neutral-400" title="Walki z udziałem min. 3 graczy z każdej drużyny">Wygrane teamfighty</span>
            <span>{team.teamfightsWon}</span>
          </>
        )}
      </div>
      <ul className="flex flex-wrap gap-3 pt-1">
        {OBJECTIVES.map(({ key, label, icon, first }) => {
          const isFirst = first ? Boolean(team[first]) : false;
          return (
            <li
              key={key}
              title={isFirst ? `${label} (pierwszy)` : label}
              className={`flex items-center gap-1 text-sm tabular-nums ${isFirst ? 'text-amber-400' : 'text-neutral-300'}`}
            >
              <img
                src={icon(team.teamId)}
                alt={label}
                width={20}
                height={20}
                loading="lazy"
                className={`h-5 w-5 object-contain ${isFirst ? 'drop-shadow-[0_0_3px_rgb(251,191,36)]' : ''}`}
              />
              {team[key] as number}
            </li>
          );
        })}
      </ul>
    </section>
  );
}

export default function TeamStats({ teams, myTeamId }: { teams: TeamStatsData[]; myTeamId?: number }) {
  const mine = teams.find((t) => t.teamId === myTeamId) ?? teams[0];
  const other = teams.find((t) => t !== mine);
  if (!mine) return null;

  return (
    <div className="grid gap-4 sm:grid-cols-2">
      <TeamColumn team={mine} isMyTeam />
      {other && <TeamColumn team={other} isMyTeam={false} />}
    </div>
  );
}
