import { spellIcon } from '@/lib/ddragon';

const SKILLS = ['Q', 'W', 'E', 'R'] as const;
const LEVELS = 18;

type Spell = { name: string; image: { full: string } };

export default function SkillGrid({
  levels,
  spells,
  version,
}: {
  levels: { skill: string; derived: boolean }[];
  spells: Spell[];
  version: string;
}) {
  return (
      <div className="overflow-x-auto">
      <table className="border-separate border-spacing-1 text-xs">
        <thead>
          <tr>
            <th />
            {Array.from({ length: LEVELS }, (_, i) => (
              <th key={i} className="w-7 text-center font-normal text-neutral-500">
                {i + 1}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {SKILLS.map((s, si) => {
            const sp = spells[si];
            return (
              <tr key={s}>
                <td className="pr-2">
                  <div className="flex items-center gap-1.5">
                    {sp ? (
                      <img src={spellIcon(version, sp.image.full)} alt={sp.name} title={sp.name} width={24} height={24} className="h-6 w-6 rounded" />
                    ) : (
                      <div className="h-6 w-6 rounded bg-neutral-800" />
                    )}
                    <span className="w-3 font-semibold text-neutral-300">{s}</span>
                  </div>
                </td>
                {levels.map((l, i) => (
                  <td
                    key={i}
                    className={`h-7 w-7 rounded text-center font-semibold ${
                      l.skill === s
                        ? l.derived
                          ? 'bg-blue-500/30 text-blue-200'
                          : s === 'R'
                            ? 'bg-amber-500 text-neutral-950'
                            : 'bg-blue-500 text-white'
                        : 'bg-neutral-800/60'
                    }`}
                  >
                    {l.skill === s ? s : ''}
                  </td>
                ))}
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
