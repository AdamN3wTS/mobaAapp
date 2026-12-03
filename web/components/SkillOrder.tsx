import { spellIcon } from '@/lib/ddragon';
import SkillGrid from '@/components/SkillGrid';
import { SampleBadge } from '@/components/ui/Skeleton';

export interface SkillOrderStat {
  skillOrder: string;
  games: number;
  winRate: number;
  pickRate: number;
}

const SKILLS = ['Q', 'W', 'E', 'R'] as const;
const LEVELS = 18;
const R_LEVELS = [6, 11, 16];
const MAX_POINTS: Record<string, number> = { Q: 5, W: 5, E: 5, R: 3 };

const pct = (v: number) => `${v.toFixed(1)}%`;

function maxPriority(order: string): string[] {
  const basic = ['Q', 'W', 'E'];
  const count = (s: string) => [...order].filter((c) => c === s).length;
  const firstReach = (s: string) => {
    const target = count(s);
    let n = 0;
    for (let i = 0; i < order.length; i++) if (order[i] === s && ++n === target) return i;
    return Infinity;
  };
  return basic.sort((a, b) => count(b) - count(a) || firstReach(a) - firstReach(b));
}

function fullOrder(order: string): { skill: string; derived: boolean }[] {
  const result = [...order].map((skill) => ({ skill, derived: false }));
  const points: Record<string, number> = { Q: 0, W: 0, E: 0, R: 0 };
  for (const c of order) points[c] = (points[c] ?? 0) + 1;
  const priority = maxPriority(order);

  for (let level = order.length + 1; level <= LEVELS; level++) {
    let skill: string | undefined;
    if (R_LEVELS.includes(level) && points.R < MAX_POINTS.R) skill = 'R';
    else skill = priority.find((s) => points[s] < MAX_POINTS[s]);
    if (!skill) break;
    points[skill]++;
    result.push({ skill, derived: true });
  }
  return result;
}

export default function SkillOrder({
  orders,
  spells,
  version,
}: {
  orders: SkillOrderStat[];
  spells: { name: string; image: { full: string } }[];
  version: string;
}) {
  if (orders.length === 0) {
    return <p className="text-sm text-neutral-400">Za mało meczów z timeline, żeby pokazać kolejność umiejętności.</p>;
  }

  const top = orders[0];
  const levels = fullOrder(top.skillOrder);
  const priority = maxPriority(top.skillOrder);

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center gap-3 text-sm">
        <span className="text-neutral-400">Priorytet:</span>
        {priority.map((s, i) => {
          const sp = spells[SKILLS.indexOf(s as (typeof SKILLS)[number])];
          return (
            <span key={s} className="flex items-center gap-2">
              {i > 0 && <span className="text-neutral-500">›</span>}
              {sp && (
                <img src={spellIcon(version, sp.image.full)} alt={sp.name} title={sp.name} width={28} height={28} className="h-7 w-7 rounded" />
              )}
              <span className="font-semibold">{s}</span>
            </span>
          );
        })}
        <span className="ml-auto flex items-center gap-2">
          <SampleBadge games={top.games} />
          <span className="rounded-lg bg-neutral-800 px-3 py-1 text-neutral-400">
            {pct(top.winRate)} WR · {pct(top.pickRate)} PR · {top.games} gier
          </span>
        </span>
      </div>

      <SkillGrid levels={levels} spells={spells} version={version} />
    </div>
  );
}
