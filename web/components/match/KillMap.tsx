'use client';

import { useState } from 'react';
import { formatTime } from '@/lib/objectives';
import type { KillEvent, MatchParticipantDetail, Teamfight } from '@/types/match';

const MIN = { x: -120, y: -120 };
const MAX = { x: 14870, y: 14980 };
const toPct = (x: number, y: number) => ({
  left: ((x - MIN.x) / (MAX.x - MIN.x)) * 100,
  top: (1 - (y - MIN.y) / (MAX.y - MIN.y)) * 100,
});

type Filter = 'all' | 'mine' | 'fights';

export default function KillMap({
  kills,
  teamfights,
  participants,
  currentPuuid,
  version,
}: {
  kills: KillEvent[];
  teamfights: Teamfight[];
  participants: MatchParticipantDetail[];
  currentPuuid: string;
  version: string;
}) {
  const [filter, setFilter] = useState<Filter>('all');
  const byId = new Map(participants.map((p) => [p.participantNumber, p]));
  const me = participants.find((p) => p.puuid === currentPuuid);
  const myId = me?.participantNumber ?? -1;
  const myTeam = me?.teamId ?? 100;

  const killTeam = (k: KillEvent) => {
    const killer = byId.get(k.killerId);
    if (killer) return killer.teamId;
    const victim = byId.get(k.victimId);
    return victim ? (victim.teamId === 100 ? 200 : 100) : 0;
  };

  const visible =
    filter === 'mine'
      ? kills.filter((k) => k.killerId === myId || k.victimId === myId || k.assistIds.includes(myId))
      : filter === 'fights'
        ? []
        : kills;

  const name = (id: number) => (id === 0 ? 'Wieża / minion' : (byId.get(id)?.championName ?? `#${id}`));

  return (
    <div className="space-y-3">
      <div className="flex flex-wrap items-center gap-2 text-xs">
        {(
          [
            ['all', 'Wszystkie zabójstwa'],
            ['mine', 'Z moim udziałem'],
            ['fights', `Teamfighty (${teamfights.length})`],
          ] as [Filter, string][]
        ).map(([key, label]) => (
          <button
            key={key}
            type="button"
            onClick={() => setFilter(key)}
            className={`rounded-lg px-3 py-1 transition-colors ${
              filter === key ? 'bg-blue-500/20 text-blue-300' : 'bg-neutral-800 text-neutral-400 hover:bg-neutral-700'
            }`}
          >
            {label}
          </button>
        ))}
        <span className="ml-auto flex items-center gap-3 text-neutral-400">
          <span className="flex items-center gap-1">
            <span className="inline-block h-2.5 w-2.5 rounded-full bg-blue-500" /> twoja drużyna
          </span>
          <span className="flex items-center gap-1">
            <span className="inline-block h-2.5 w-2.5 rounded-full bg-red-500" /> przeciwnik
          </span>
        </span>
      </div>

      <div className="relative mx-auto aspect-square w-full max-w-md overflow-hidden rounded-xl border border-neutral-800">
        <img
          src={`https://ddragon.leagueoflegends.com/cdn/${version}/img/map/map11.png`}
          alt="Summoner's Rift"
          className="h-full w-full object-cover opacity-60"
        />

        {visible.map((k, i) => {
          const pos = toPct(k.x, k.y);
          const mineTeam = killTeam(k) === myTeam;
          const involvesMe = k.killerId === myId || k.victimId === myId || k.assistIds.includes(myId);
          const tip = `${formatTime(k.timestampMs)} · ${name(k.killerId)} → ${name(k.victimId)}${
            k.shutdownBounty > 0 ? ` (shutdown ${k.shutdownBounty}g)` : ''
          }`;
          return (
            <span
              key={i}
              title={tip}
              className={`absolute -translate-x-1/2 -translate-y-1/2 cursor-help rounded-full ring-2 ring-neutral-950 transition-transform hover:z-10 motion-safe:hover:scale-150 ${
                mineTeam ? 'bg-blue-500' : 'bg-red-500'
              } ${involvesMe && filter === 'all' ? 'h-3.5 w-3.5' : 'h-2.5 w-2.5'}`}
              style={{ left: `${pos.left}%`, top: `${pos.top}%` }}
            />
          );
        })}

        {filter === 'fights' &&
          teamfights.map((f, i) => {
            const pos = toPct(f.x, f.y);
            const won = f.winnerTeamId === myTeam;
            const lost = f.winnerTeamId != null && !won;
            const mineKills = myTeam === 100 ? f.blueKills : f.redKills;
            const theirKills = myTeam === 100 ? f.redKills : f.blueKills;
            return (
              <span
                key={i}
                title={`${formatTime(f.startMs)}–${formatTime(f.endMs)} · ${mineKills}:${theirKills} ${won ? '(wygrany)' : lost ? '(przegrany)' : '(remis)'}`}
                className={`absolute flex h-7 w-7 -translate-x-1/2 -translate-y-1/2 items-center justify-center rounded-full border-2 text-[10px] font-bold text-white ${
                  won ? 'border-blue-400 bg-blue-500/40' : lost ? 'border-red-400 bg-red-500/40' : 'border-neutral-300 bg-neutral-500/40'
                }`}
                style={{ left: `${pos.left}%`, top: `${pos.top}%` }}
              >
                {i + 1}
              </span>
            );
          })}
      </div>

      {filter === 'fights' && (
        <ul className="space-y-1 text-sm">
          {teamfights.length === 0 && <li className="text-neutral-400">Brak teamfightów w tym meczu.</li>}
          {teamfights.map((f, i) => {
            const mineKills = myTeam === 100 ? f.blueKills : f.redKills;
            const theirKills = myTeam === 100 ? f.redKills : f.blueKills;
            const won = f.winnerTeamId === myTeam;
            const lost = f.winnerTeamId != null && !won;
            return (
              <li key={i} className="flex items-center justify-between rounded-lg bg-neutral-800/50 px-3 py-1.5">
                <span className="text-neutral-300">
                  #{i + 1} · {formatTime(f.startMs)}–{formatTime(f.endMs)}
                </span>
                <span className="tabular-nums">
                  {mineKills} : {theirKills}{' '}
                  <span className={won ? 'text-blue-400' : lost ? 'text-red-400' : 'text-neutral-400'}>
                    {won ? 'wygrany' : lost ? 'przegrany' : 'remis'}
                  </span>
                </span>
              </li>
            );
          })}
        </ul>
      )}
    </div>
  );
}
