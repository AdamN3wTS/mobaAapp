import { itemIcon } from '@/lib/ddragon';
import { formatTime } from '@/lib/objectives';
import type { ItemPurchase } from '@/types/match';

const SAME_BACK_MS = 45_000;

export default function BuildTimeline({
  purchases,
  items,
  version,
}: {
  purchases: ItemPurchase[];
  items: Record<string, { name: string }>;
  version: string;
}) {
  if (purchases.length === 0) return <p className="text-sm text-neutral-400">Brak danych o zakupach.</p>;

  const backs: ItemPurchase[][] = [];
  for (const p of purchases) {
    const last = backs[backs.length - 1];
    if (last && p.timestampMs - last[last.length - 1].timestampMs < SAME_BACK_MS) last.push(p);
    else backs.push([p]);
  }

  return (
    <ol className="flex flex-wrap items-start gap-x-2 gap-y-3">
      {backs.map((back, i) => (
        <li key={i} className="flex items-center gap-2">
          {i > 0 && <span className="text-neutral-600">›</span>}
          <div className="rounded-lg bg-neutral-800/50 px-2 py-1.5">
            <div className="flex gap-1">
              {back.map((p, j) => {
                const name = items[String(p.itemId)]?.name ?? String(p.itemId);
                return (
                  <img key={j} src={itemIcon(version, p.itemId)} alt={name} title={name} width={28} height={28} className="h-7 w-7 rounded" />
                );
              })}
            </div>
            <div className="mt-1 text-center text-[10px] tabular-nums text-neutral-500">{formatTime(back[0].timestampMs)}</div>
          </div>
        </li>
      ))}
    </ol>
  );
}
