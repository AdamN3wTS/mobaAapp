'use client';

import ChampionIcon from '@/components/ChampionIcon';
import type { LaneComparison as LaneComparisonData, LanePlayer } from '@/types/match';

type Stat = { label: string; value: (p: LanePlayer) => number; format?: (v: number) => string; lowerIsBetter?: boolean };

const BASE_STATS: Stat[] = [
  { label: 'KDA', value: (p) => p.kda, format: (v) => v.toFixed(2) },
  { label: 'Obrażenia / min', value: (p) => p.damagePerMinute, format: (v) => v.toFixed(0) },
  { label: 'Złoto / min', value: (p) => p.goldPerMinute, format: (v) => v.toFixed(0) },
  { label: 'CS / min', value: (p) => p.csPerMinute, format: (v) => v.toFixed(1) },
  { label: 'Wizja', value: (p) => p.visionScore },
  { label: 'Poziom', value: (p) => p.level },
];

const AT10_TIMELINE: Stat[] = [
  { label: 'CS @10', value: (p) => p.csAt10 ?? 0 },
  { label: 'Złoto @10', value: (p) => p.goldAt10 ?? 0 },
  { label: 'XP @10', value: (p) => p.xpAt10 ?? 0 },
];
const AT10_FALLBACK: Stat[] = [{ label: 'CS @10', value: (p) => p.laneCsAt10 }];

const HEURISTICS: Stat[] = [
  { label: 'Minuty na linii (2–14)', value: (p) => p.minutesOnLane ?? 0 },
  { label: 'Śmierci od ganków', value: (p) => p.deathsToGanks ?? 0, lowerIsBetter: true },
  { label: 'Roamy', value: (p) => p.roamCount ?? 0 },
];
const JUNGLE_HEURISTICS: Stat[] = [{ label: 'Udane ganki', value: (p) => p.gankKills ?? 0 }];

function PlayerHeader({ p, align }: { p: LanePlayer; align: 'left' | 'right' }) {
  return (
    <div className={`flex items-center gap-2 ${align === 'right' ? 'flex-row-reverse text-right' : ''}`}>
      <ChampionIcon championId={p.championId} name={p.championName} size={40} />
      <div className="min-w-0">
        <div className="truncate text-sm font-semibold">{p.gameName}</div>
        <div className="text-xs text-neutral-400 tabular-nums">
          {p.kills}/{p.deaths}/{p.assists}
        </div>
      </div>
    </div>
  );
}

function CompareBar({ left, right }: { left: number; right: number }) {
  const total = left + right;
  const leftPct = total > 0 ? (left / total) * 100 : 50;
  return (
    <div className="flex h-2 overflow-hidden rounded-full bg-neutral-700">
      <div className="bg-blue-500" style={{ width: `${leftPct}%` }} />
      <div className="flex-1 bg-red-500" />
    </div>
  );
}

export default function LaneComparison({ data }: { data: LaneComparisonData }) {
  const { player, opponent } = data;

  if (!opponent) {
    return <p className="text-sm text-neutral-400">Brak przeciwnika na linii w tym trybie gry.</p>;
  }

  const hasTimeline = player.csAt10 != null && opponent.csAt10 != null;
  const isJungle = player.gankKills != null && opponent.gankKills != null;
  const hasHeuristics = isJungle || (player.minutesOnLane != null && opponent.minutesOnLane != null);
  const stats = [
    ...BASE_STATS,
    ...(hasTimeline ? AT10_TIMELINE : AT10_FALLBACK),
    ...(hasHeuristics ? (isJungle ? JUNGLE_HEURISTICS : HEURISTICS) : []),
  ];

  return (
    <div className="space-y-3">
      <div className="grid grid-cols-2 gap-4">
        <PlayerHeader p={player} align="left" />
        <PlayerHeader p={opponent} align="right" />
      </div>
      <ul className="space-y-2">
        {stats.map((s) => {
          const l = s.value(player);
          const r = s.value(opponent);
          const fmt = s.format ?? ((v: number) => String(v));
          const leftBetter = s.lowerIsBetter ? l < r : l > r;
          const rightBetter = s.lowerIsBetter ? r < l : r > l;
          return (
            <li key={s.label}>
              <div className="mb-1 flex justify-between text-xs tabular-nums">
                <span className={leftBetter ? 'font-bold text-blue-300' : 'text-neutral-300'}>{fmt(l)}</span>
                <span className="text-neutral-500">{s.label}</span>
                <span className={rightBetter ? 'font-bold text-red-300' : 'text-neutral-300'}>{fmt(r)}</span>
              </div>
              <CompareBar left={l} right={r} />
            </li>
          );
        })}
      </ul>
    </div>
  );
}
