import type { GoldBreakdown } from '@/types/match';

const SOURCES: { key: keyof Omit<GoldBreakdown, 'total'>; label: string; color: string; hint: string }[] = [
  { key: 'farm', label: 'Farma', color: '#338ced', hint: 'CS z linii × ~21 + CS z dżungli × ~30 (przybliżenie)' },
  { key: 'kills', label: 'Zabójstwa', color: '#e76624', hint: 'Bounty + shutdown z killi (dokładne)' },
  { key: 'structures', label: 'Struktury', color: '#00a888', hint: 'Wieże × ~275 + płytki × ~125 (przybliżenie)' },
  { key: 'baron', label: 'Baron', color: '#d28e05', hint: '300 za każdego barona drużyny' },
  { key: 'passive', label: 'Pasywne i inne', color: '#e24d8b', hint: 'Reszta: pasywny przychód, asysty, item supporta…' },
];

const fmt = (v: number) => v.toLocaleString('pl-PL');

function StackedBar({ g, label }: { g: GoldBreakdown; label: string }) {
  const total = Math.max(g.total, 1);
  return (
    <div>
      <div className="mb-1 flex justify-between text-xs text-neutral-400">
        <span>{label}</span>
        <span className="tabular-nums">{fmt(g.total)} złota</span>
      </div>
      <div className="flex h-4 gap-0.5 overflow-hidden rounded">
        {SOURCES.filter((s) => g[s.key] > 0).map((s) => (
          <div
            key={s.key}
            title={`${s.label}: ${fmt(g[s.key])} (${((g[s.key] / total) * 100).toFixed(0)}%)`}
            style={{ width: `${(g[s.key] / total) * 100}%`, background: s.color }}
          />
        ))}
      </div>
    </div>
  );
}

export default function GoldSources({
  mine,
  theirs,
  theirLabel,
}: {
  mine: GoldBreakdown;
  theirs?: GoldBreakdown | null;
  theirLabel?: string;
}) {
  return (
    <div className="space-y-4">
      <div className="space-y-3">
        <StackedBar g={mine} label="Ty" />
        {theirs && <StackedBar g={theirs} label={theirLabel ?? 'Przeciwnik'} />}
      </div>

      <table className="w-full text-sm">
        <thead>
          <tr className="text-xs text-neutral-500">
            <th className="py-1 text-left font-normal">Źródło</th>
            <th className="text-right font-normal">Ty</th>
            {theirs && <th className="text-right font-normal">{theirLabel ?? 'Przeciwnik'}</th>}
          </tr>
        </thead>
        <tbody>
          {SOURCES.map((s) => (
            <tr key={s.key} className="border-t border-neutral-800" title={s.hint}>
              <td className="py-1.5">
                <span className="flex items-center gap-2 text-neutral-300">
                  <span className="inline-block h-2.5 w-2.5 rounded-sm" style={{ background: s.color }} />
                  {s.label}
                </span>
              </td>
              <td className="text-right tabular-nums text-neutral-200">{fmt(mine[s.key])}</td>
              {theirs && <td className="text-right tabular-nums text-neutral-400">{fmt(theirs[s.key])}</td>}
            </tr>
          ))}
        </tbody>
      </table>
      <p className="text-xs text-neutral-500">
        Złoto z zabójstw i barona jest dokładne, farma i struktury to przybliżenie, a „pasywne i inne” to reszta do łącznej kwoty.
      </p>
    </div>
  );
}
