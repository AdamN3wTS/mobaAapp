import { itemIcon } from '@/lib/ddragon';
import { SampleBadge } from '@/components/ui/Skeleton';

export interface BuildOrderStat {
  item1: number;
  item2: number;
  item3: number;
  games: number;
  winRate: number;
  pickRate: number;
}

const pct = (v: number) => `${v.toFixed(1)}%`;
const wrColor = (wr: number) => (wr >= 52 ? 'text-blue-400' : wr <= 48 ? 'text-red-400' : 'text-neutral-200');

export default function BuildOrder({
  builds,
  items,
  version,
}: {
  builds: BuildOrderStat[];
  items: Record<string, { name: string }>;
  version: string;
}) {
  if (builds.length === 0) {
    return <p className="text-sm text-neutral-400">Za mało meczów z timeline, żeby pokazać kolejność budowania.</p>;
  }

  return (
    <ul className="space-y-2">
      {builds.map((b) => {
        const ids = [b.item1, b.item2, b.item3];
        return (
          <li
            key={ids.join('-')}
            className="group flex flex-wrap items-center gap-3 rounded-xl border border-transparent bg-neutral-800/50 px-4 py-3 transition-colors hover:border-neutral-700 hover:bg-neutral-800"
          >
            <div className="flex items-center gap-2">
              {ids.map((id, i) => {
                const name = items[String(id)]?.name ?? `Item ${id}`;
                return (
                  <span key={i} className="flex items-center gap-2">
                    {i > 0 && <span className="text-neutral-500">→</span>}
                    <img
                      src={itemIcon(version, id)}
                      alt={name}
                      title={name}
                      width={40}
                      height={40}
                      className="h-10 w-10 rounded-lg ring-1 ring-neutral-700 transition-transform motion-safe:group-hover:scale-105"
                    />
                  </span>
                );
              })}
            </div>
            <div className="ml-auto flex items-center gap-2 text-right text-sm tabular-nums">
              <SampleBadge games={b.games} />
              <span className={`font-semibold ${wrColor(b.winRate)}`}>{pct(b.winRate)} WR</span>
              <span className="text-neutral-400">
                {' '}
                · {pct(b.pickRate)} PR · {b.games} gier
              </span>
            </div>
          </li>
        );
      })}
    </ul>
  );
}
