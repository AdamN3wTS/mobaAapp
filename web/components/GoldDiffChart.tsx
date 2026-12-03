'use client';

import { useId, useState } from 'react';
import type { GoldDiffPoint } from '@/types/match';

const W = 640;
const H = 200;
const PAD = { top: 12, right: 12, bottom: 24, left: 44 };
const PLOT_W = W - PAD.left - PAD.right;
const PLOT_H = H - PAD.top - PAD.bottom;

const MINE = '#3b82f6';
const THEIRS = '#ef4444';

const fmtGold = (v: number) => {
  const a = Math.abs(v);
  const s = a >= 1000 ? `${(a / 1000).toFixed(1)}k` : String(a);
  return v > 0 ? `+${s}` : v < 0 ? `−${s}` : '0';
};

function niceStep(max: number) {
  const raw = max / 2;
  const pow = 10 ** Math.floor(Math.log10(Math.max(raw, 1)));
  const n = raw / pow;
  return (n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10) * pow;
}

export default function GoldDiffChart({ points, myTeamId }: { points: GoldDiffPoint[]; myTeamId?: number }) {
  const clipId = useId();
  const [hover, setHover] = useState<number | null>(null);

  if (points.length < 2) return <p className="text-sm text-neutral-400">Za mało danych do wykresu.</p>;

  const sign = myTeamId === 200 ? -1 : 1;
  const data = points.map((p) => ({ ...p, v: p.diff * sign }));

  const maxMinute = data[data.length - 1].minute || 1;
  const step = niceStep(Math.max(...data.map((d) => Math.abs(d.v)), 1000));
  const yMax = Math.ceil(Math.max(...data.map((d) => Math.abs(d.v)), 1000) / step) * step;

  const x = (m: number) => PAD.left + (m / maxMinute) * PLOT_W;
  const y = (v: number) => PAD.top + ((yMax - v) / (2 * yMax)) * PLOT_H;
  const y0 = y(0);

  const line = data.map((d, i) => `${i ? 'L' : 'M'}${x(d.minute)},${y(d.v)}`).join(' ');
  const area = `${line} L${x(data[data.length - 1].minute)},${y0} L${x(data[0].minute)},${y0} Z`;

  const ticks = [-yMax, -yMax / 2, 0, yMax / 2, yMax];
  const minuteTicks = Array.from({ length: Math.floor(maxMinute / 5) + 1 }, (_, i) => i * 5);

  const onMove = (e: React.PointerEvent<SVGRectElement>) => {
    const rect = e.currentTarget.getBoundingClientRect();
    const minute = ((e.clientX - rect.left) / rect.width) * maxMinute;
    let best = 0;
    for (let i = 1; i < data.length; i++)
      if (Math.abs(data[i].minute - minute) < Math.abs(data[best].minute - minute)) best = i;
    setHover(best);
  };

  const h = hover != null ? data[hover] : null;
  const mineGold = h ? (myTeamId === 200 ? h.redGold : h.blueGold) : 0;
  const theirGold = h ? (myTeamId === 200 ? h.blueGold : h.redGold) : 0;

  return (
    <div className="relative">
      <svg viewBox={`0 0 ${W} ${H}`} className="w-full h-auto" role="img" aria-label="Różnica złota drużyn w czasie">
        <defs>
          <clipPath id={`${clipId}-above`}>
            <rect x={PAD.left} y={PAD.top} width={PLOT_W} height={y0 - PAD.top} />
          </clipPath>
          <clipPath id={`${clipId}-below`}>
            <rect x={PAD.left} y={y0} width={PLOT_W} height={PAD.top + PLOT_H - y0} />
          </clipPath>
        </defs>

        {ticks.map((t) => (
          <g key={t}>
            <line
              x1={PAD.left}
              x2={W - PAD.right}
              y1={y(t)}
              y2={y(t)}
              stroke={t === 0 ? '#737373' : '#262626'}
              strokeWidth={1}
            />
            <text x={PAD.left - 6} y={y(t)} dy="0.35em" textAnchor="end" className="fill-neutral-500" fontSize={10}>
              {fmtGold(t)}
            </text>
          </g>
        ))}
        {minuteTicks.map((m) => (
          <text key={m} x={x(m)} y={H - 6} textAnchor="middle" className="fill-neutral-500" fontSize={10}>
            {m}′
          </text>
        ))}

        <path d={area} fill={MINE} fillOpacity={0.15} clipPath={`url(#${clipId}-above)`} />
        <path d={area} fill={THEIRS} fillOpacity={0.15} clipPath={`url(#${clipId}-below)`} />
        <path d={line} fill="none" stroke={MINE} strokeWidth={2} clipPath={`url(#${clipId}-above)`} strokeLinejoin="round" />
        <path d={line} fill="none" stroke={THEIRS} strokeWidth={2} clipPath={`url(#${clipId}-below)`} strokeLinejoin="round" />

        <text x={W - PAD.right - 4} y={PAD.top + 10} textAnchor="end" className="fill-neutral-400" fontSize={10}>
          ▲ przewaga twojej drużyny
        </text>
        <text x={W - PAD.right - 4} y={PAD.top + PLOT_H - 4} textAnchor="end" className="fill-neutral-400" fontSize={10}>
          ▼ przewaga przeciwnika
        </text>

        {h && (
          <g pointerEvents="none">
            <line x1={x(h.minute)} x2={x(h.minute)} y1={PAD.top} y2={PAD.top + PLOT_H} stroke="#a3a3a3" strokeWidth={1} />
            <circle
              cx={x(h.minute)}
              cy={y(h.v)}
              r={4}
              fill={h.v >= 0 ? MINE : THEIRS}
              stroke="#171717"
              strokeWidth={2}
            />
          </g>
        )}

        <rect
          x={PAD.left}
          y={PAD.top}
          width={PLOT_W}
          height={PLOT_H}
          fill="transparent"
          onPointerMove={onMove}
          onPointerLeave={() => setHover(null)}
        />
      </svg>

      {h && (
        <div
          className="pointer-events-none absolute top-0 rounded-lg border border-neutral-700 bg-neutral-900/95 px-3 py-2 text-xs shadow-lg tabular-nums"
          style={{
            left: `${(x(h.minute) / W) * 100}%`,
            transform: x(h.minute) > W / 2 ? 'translateX(calc(-100% - 8px))' : 'translateX(8px)',
          }}
        >
          <div className="font-semibold text-neutral-200">{h.minute}. minuta</div>
          <div className="text-neutral-300">Różnica: {fmtGold(h.v)}</div>
          <div className="mt-1 flex items-center gap-1.5 text-neutral-400">
            <span className="inline-block h-2 w-2 rounded-full" style={{ background: MINE }} /> Twoja drużyna: {mineGold.toLocaleString('pl-PL')}
          </div>
          <div className="flex items-center gap-1.5 text-neutral-400">
            <span className="inline-block h-2 w-2 rounded-full" style={{ background: THEIRS }} /> Przeciwnik: {theirGold.toLocaleString('pl-PL')}
          </div>
        </div>
      )}
    </div>
  );
}
