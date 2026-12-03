import Link from 'next/link';
import ChampionIcon from '@/components/ChampionIcon';
import { itemIcon, spellIcon } from '@/lib/ddragon';
import type { MatchParticipantDetail } from '@/types/match';

const ITEM_SLOTS = 7;
const k = (n: number) => (n >= 1000 ? `${(n / 1000).toFixed(1)}k` : String(n));
const kda = (p: MatchParticipantDetail) => ((p.kills + p.assists) / Math.max(p.deaths, 1)).toFixed(2);

interface DdCatalog {
  items: Record<string, { name: string }>;
  spells: { key: string; name: string; image: { full: string } }[];
}

function TeamTable({
  players,
  label,
  win,
  currentPuuid,
  maxDamage,
  minutes,
  version,
  dd,
}: {
  players: MatchParticipantDetail[];
  label: string;
  win: boolean;
  currentPuuid: string;
  maxDamage: number;
  minutes: number;
  version: string;
  dd: DdCatalog;
}) {
  const spell = (id: number) => dd.spells.find((s) => s.key === String(id));

  return (
    <div className="overflow-x-auto">
      <table className="w-full min-w-[720px] text-sm">
        <thead>
          <tr className="text-left text-xs text-neutral-500">
            <th className="py-2 pl-2 font-normal">
              <span className={`font-semibold ${win ? 'text-blue-400' : 'text-red-400'}`}>
                {label} · {win ? 'Zwycięstwo' : 'Porażka'}
              </span>
            </th>
            <th className="font-normal">KDA</th>
            <th className="font-normal">Obrażenia</th>
            <th className="font-normal">CS</th>
            <th className="font-normal">Złoto</th>
            <th className="font-normal">Wizja</th>
            <th className="font-normal">Przedmioty</th>
          </tr>
        </thead>
        <tbody>
          {players.map((p) => {
            const isMe = p.puuid === currentPuuid;
            const s1 = spell(p.spell1Id);
            const s2 = spell(p.spell2Id);
            const items = [...p.itemIds.slice(0, ITEM_SLOTS), ...Array(Math.max(0, ITEM_SLOTS - p.itemIds.length)).fill(0)];
            return (
              <tr key={p.puuid} className={`border-t border-neutral-800 ${isMe ? 'bg-blue-500/10' : ''}`}>
                <td className="py-2 pl-2">
                  <div className="flex items-center gap-2">
                    <div className="relative">
                      <ChampionIcon championId={p.championId} name={p.championName} size={36} />
                      <span className="absolute -bottom-1 -right-1 rounded bg-neutral-900 px-1 text-[10px] text-neutral-300">
                        {p.level}
                      </span>
                    </div>
                    <div className="flex flex-col gap-0.5">
                      {[s1, s2].map((s, i) =>
                        s ? (
                          <img key={i} src={spellIcon(version, s.image.full)} alt={s.name} title={s.name} width={16} height={16} className="h-4 w-4 rounded" />
                        ) : (
                          <div key={i} className="h-4 w-4 rounded bg-neutral-800" />
                        ),
                      )}
                    </div>
                    <Link
                      href={`/summoner/${encodeURIComponent(p.gameName)}/${encodeURIComponent(p.tagLine)}`}
                      className={`max-w-[140px] truncate hover:underline ${isMe ? 'font-semibold text-white' : 'text-neutral-300'}`}
                      title={`${p.gameName}#${p.tagLine}`}
                    >
                      {p.gameName}
                    </Link>
                  </div>
                </td>
                <td className="tabular-nums">
                  <div>
                    {p.kills}/<span className="text-red-400">{p.deaths}</span>/{p.assists}
                  </div>
                  <div className="text-xs text-neutral-500">
                    {kda(p)} · {p.killParticipation.toFixed(0)}% KP
                  </div>
                </td>
                <td className="w-32 pr-3 tabular-nums">
                  <div className="text-xs text-neutral-300">{p.damage.toLocaleString('pl-PL')}</div>
                  <div className="mt-1 h-1.5 rounded-full bg-neutral-800">
                    <div
                      className={`h-1.5 rounded-full ${p.teamId === 100 ? 'bg-blue-500' : 'bg-red-500'}`}
                      style={{ width: `${maxDamage > 0 ? (p.damage / maxDamage) * 100 : 0}%` }}
                    />
                  </div>
                </td>
                <td className="tabular-nums">
                  <div>{p.cs}</div>
                  <div className="text-xs text-neutral-500">{(p.cs / minutes).toFixed(1)}/min</div>
                </td>
                <td className="tabular-nums">{k(p.gold)}</td>
                <td className="tabular-nums">
                  <div>{p.visionScore}</div>
                  <div className="text-xs text-neutral-500" title="Postawione / zniszczone / kontrolne">
                    {p.wardsPlaced}/{p.wardsKilled}/{p.controlWards}
                  </div>
                </td>
                <td>
                  <div className="flex gap-0.5">
                    {items.map((id: number, i: number) =>
                      id ? (
                        <img
                          key={i}
                          src={itemIcon(version, id)}
                          alt={dd.items[String(id)]?.name ?? String(id)}
                          title={dd.items[String(id)]?.name ?? String(id)}
                          width={24}
                          height={24}
                          className="h-6 w-6 rounded"
                        />
                      ) : (
                        <div key={i} className="h-6 w-6 rounded bg-neutral-800" />
                      ),
                    )}
                  </div>
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}

export default function Scoreboard({
  participants,
  currentPuuid,
  durationSeconds,
  version,
  dd,
}: {
  participants: MatchParticipantDetail[];
  currentPuuid: string;
  durationSeconds: number;
  version: string;
  dd: DdCatalog;
}) {
  const me = participants.find((p) => p.puuid === currentPuuid);
  const myTeam = me?.teamId ?? 100;
  const maxDamage = Math.max(...participants.map((p) => p.damage), 1);
  const minutes = Math.max(durationSeconds / 60, 1);
  const mine = participants.filter((p) => p.teamId === myTeam);
  const theirs = participants.filter((p) => p.teamId !== myTeam);

  return (
    <div className="space-y-4">
      {[
        { players: mine, label: 'Twoja drużyna' },
        { players: theirs, label: 'Przeciwnicy' },
      ].map(({ players, label }) =>
        players.length ? (
          <TeamTable
            key={label}
            players={players}
            label={label}
            win={players[0].isWin}
            currentPuuid={currentPuuid}
            maxDamage={maxDamage}
            minutes={minutes}
            version={version}
            dd={dd}
          />
        ) : null,
      )}
    </div>
  );
}
