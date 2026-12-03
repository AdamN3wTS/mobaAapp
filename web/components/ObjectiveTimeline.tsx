import { eventIcon, eventLabel, formatTime } from '@/lib/objectives';
import type { ObjectiveEvent } from '@/types/match';

const ICON = 20;
const MIN_GAP_PCT = 3;

function Lane({ events, durationMs, label }: { events: ObjectiveEvent[]; durationMs: number; label: string }) {
  const lastInRow = [-Infinity, -Infinity];
  const placed = events.map((e) => {
    const pct = Math.min((e.timestampMs / durationMs) * 100, 100);
    const row = pct - lastInRow[0] >= MIN_GAP_PCT ? 0 : pct - lastInRow[1] >= MIN_GAP_PCT ? 1 : 0;
    lastInRow[row] = pct;
    return { e, pct, row };
  });

  return (
    <div className="flex items-center gap-3">
      <div className="w-24 shrink-0 text-xs text-neutral-400">{label}</div>
      <div className="relative h-12 flex-1">
        <div className="absolute inset-x-0 top-1/2 h-px bg-neutral-800" />
        {placed.map(({ e, pct, row }, i) => (
          <img
            key={i}
            src={eventIcon(e.type, e.subType, e.teamId)}
            alt={eventLabel(e.type, e.subType, e.laneType)}
            title={`${formatTime(e.timestampMs)} · ${eventLabel(e.type, e.subType, e.laneType)}`}
            width={ICON}
            height={ICON}
            loading="lazy"
            className={`absolute h-5 w-5 -translate-x-1/2 object-contain ${
              e.type === 'DRAGON_SOUL' ? 'rounded-full ring-2 ring-amber-400' : ''
            }`}
            style={{ left: `${pct}%`, top: row === 0 ? 2 : 26 }}
          />
        ))}
      </div>
    </div>
  );
}

export default function ObjectiveTimeline({
  events,
  durationSeconds,
  myTeamId,
}: {
  events: ObjectiveEvent[];
  durationSeconds: number;
  myTeamId?: number;
}) {
  if (events.length === 0) return <p className="text-sm text-neutral-400">Brak obiektywów w tym meczu.</p>;

  const durationMs = Math.max(durationSeconds * 1000, events[events.length - 1].timestampMs, 1);
  const mine = myTeamId ?? 100;
  const minuteTicks = Array.from({ length: Math.floor(durationSeconds / 300) + 1 }, (_, i) => i * 5);

  return (
    <div className="space-y-1">
      <Lane events={events.filter((e) => e.teamId === mine)} durationMs={durationMs} label="Twoja drużyna" />
      <Lane events={events.filter((e) => e.teamId !== mine)} durationMs={durationMs} label="Przeciwnicy" />
      <div className="flex items-center gap-3">
        <div className="w-24 shrink-0" />
        <div className="relative h-4 flex-1 text-[10px] text-neutral-500">
          {minuteTicks.map((m) => (
            <span key={m} className="absolute -translate-x-1/2" style={{ left: `${((m * 60000) / durationMs) * 100}%` }}>
              {m}′
            </span>
          ))}
        </div>
      </div>
    </div>
  );
}
