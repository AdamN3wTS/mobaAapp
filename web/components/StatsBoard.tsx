'use client';

import { useEffect, useState } from 'react';
import { getStats } from '@/lib/api';
import ChampionIcon from '@/components/ChampionIcon';
import Link from 'next/link';
import { tabClass } from '@/lib/ui';

const tabs = [['ALL', 'Ogólnie'], ['TOP', 'Top'], ['JUNGLE', 'Jungle'], ['MIDDLE', 'Mid'], ['BOTTOM', 'Bot'], ['UTILITY', 'Support']];
const lists = [['Win Rate', 'winRate'], ['Pick Rate', 'pickRate'], ['Ban Rate', 'banRate']];
// Do rankingu winrate łapią się tylko championi wystarczająco często grani:
// min. udział w meczach (skaluje się z ilością danych) oraz dolna granica liczby gier.
const MIN_PICK_RATE = 0.015;
const MIN_GAMES = 100;
const MIN_LIST = 5;
const pct = (v: number) => (v * 100).toFixed(1) + '%';
const top5 = (arr: any[], k: string) => [...arr].sort((a, b) => b[k] - a[k]).slice(0, 5);

export default function StatsBoard() {
  const [s, setS] = useState<any>(null);
  const [tab, setTab] = useState('ALL');

  useEffect(() => { getStats().then(setS); }, []);
  if (!s) return <p className="text-neutral-500">Ładowanie statystyk...</p>;

  const bans = Object.fromEntries(s.statsBans.map((b: any) => [b.championId, b.banRate]));

  const all: any = {};
  s.statsPositions.forEach((p: any) => p.stats.forEach((c: any) => {
    const a = (all[c.championId] ??= { championId: c.championId, championName: c.championName, games: 0, wins: 0, pickRate: 0 });
    a.games += c.games;
    a.wins += c.winRate * c.games;
    a.pickRate += c.pickRate;
  }));

  const champs = (tab === 'ALL'
    ? Object.values(all).map((a: any) => ({ ...a, winRate: a.wins / a.games }))
    : s.statsPositions.find((p: any) => p.teamPosition === tab)?.stats ?? []
  ).map((c: any) => ({ ...c, banRate: bans[c.championId] ?? 0 }));

  const reliable = champs.filter((c: any) => c.games >= MIN_GAMES && c.pickRate >= MIN_PICK_RATE);
  const winRatePool = reliable.length >= MIN_LIST
    ? reliable
    : [...champs].sort((a: any, b: any) => b.games - a.games).slice(0, MIN_LIST);

  const source = (k: string) =>
    k === 'winRate' ? winRatePool
    : k === 'banRate' && tab === 'ALL' ? s.statsBans
    : champs;

  return (
    <div className="w-full bg-neutral-900 p-4 rounded-2xl shadow-xl border border-neutral-800 text-left">
      <div className="flex flex-wrap gap-2 mb-4">
        {tabs.map(([k, l]) => (
          <button key={k} onClick={() => setTab(k)}
            className={tabClass(tab === k)}>
            {l}
          </button>
        ))}
      </div>
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
        {lists.map(([title, k]) => (
          
          <div key={k} className="bg-neutral-800/50 rounded-xl p-4">
            <h3 className="font-semibold text-blue-400 mb-3">Top 5 {title}</h3>
            <ol className="space-y-2">
              {top5(source(k), k).map((c: any, i: number) => (
                <li key={c.championId}>
                  <Link
                    href={
                      tab.toLocaleLowerCase() === 'all'
                        ? `/champion/${c.championName.toLowerCase()}`
                        : `/champion/${c.championName.toLowerCase()}/${tab.toLowerCase()}`
                    }
                    className="flex justify-between items-center text-sm gap-2"
                  >
                    <span className="flex items-center gap-2 min-w-0">
                      <span className="text-neutral-500 w-4">{i + 1}.</span>
                      <ChampionIcon championId={c.championId} name={c.championName} size={28} />
                      <span className="truncate">{c.championName}</span>
                    </span>
                    <span className="font-bold">{pct(c[k])}</span>
                  </Link>
                </li>
              ))}
            </ol>
          </div>
        ))}
      </div>
    </div>
  );
}