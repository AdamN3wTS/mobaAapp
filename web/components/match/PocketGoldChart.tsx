'use client';

import { useState } from 'react';
import type { GoldFrame } from '@/types/match';

const W = 640;
const H = 180;
const PAD = { top: 12, right: 12, bottom: 24, left: 44 };
const PLOT_W = W - PAD.left - PAD.right;
const PLOT_H = H - PAD.top - PAD.bottom;

const fmt = (v: number) => (v >= 1000 ? `${(v / 1000).toFixed(1)}k` : String(v));

interface Series {
  label: string;
  color: string;
  frames: GoldFrame[];
}

export default function PocketGoldChart({ mine, theirs }: { mine: Series; theirs?: Series }) {
  const [hover, setHover] = useState<number | null>(null);
  const series = theirs ? [mine, theirs] : [mine];
  const all = series.flatMap((s) => s.frames);
  if (mine.frames.length < 2) return <p className="text-sm text-neutral-400">Za mało danych do wykresu.</p>;

  const maxMinute = Math.max(...all.map((f) => f.minute), 1);
  const rawMax = Math.max(...all.map((f) => f.currentGold), 500);
  const step = rawMax > 3000 ? 1000 : 500;
  const yMax = Math.ceil(rawMax / step) * step;

  const x = (m: number) => PAD.left + (m / maxMinute) * PLOT_W;
  const y = (v: number) => PAD.top + (1 - v / yMax) * PLOT_H;
  const path = (frames: GoldFrame[]) => frames.map((f, i) => `${i ? 'L' : 'M'}${x(f.minute)},${y(f.currentGold)}`).join(' ');

  const yTicks = Array.from({ length: Math.floor(yMax / step) + 1 }, (_, i) => i * step);
  const xTicks = Array.from({ length: Math.floor(maxMinute / 5) + 1 }, (_, i) => i * 5);

  const onMove = (e: React.PointerEvent<SVGRectElement>) => {
    const rect = e.currentTarget.getBoundingClientRect();
    setHover(Math.round(((e.clientX - rect.left) / rect.width) * maxMinute));
  };
  const at = (s: Series, m: number) => s.frames.find((f) => f.minute === m);

  return (
    <div className="space-y-2">
      <div className="flex gap-4 text-xs text-neutral-400">
        {series.map((s) => (
          <span key={s.label} className="flex items-center gap-1.5">
            <span className="inline-block h-0.5 w-4 rounded" style={{ background: s.color }} /> {s.label}
          </span>
        ))}
      </div>
      <div className="relative">
        <svg viewBox={`0 0 ${W} ${H}`} className="h-auto w-full" role="img" aria-label="Złoto w kieszeni w czasie">
          {yTicks.map((t) => (
            <g key={t}>
              <line x1={PAD.left} x2={W - PAD.right} y1={y(t)} y2={y(t)} stroke={t === 0 ? '#525252' : '#262626'} strokeWidth={1} />
              <text x={PAD.left - 6} y={y(t)} dy="0.35em" textAnchor="end" className="fill-neutral-500" fontSize={10}>
                {fmt(t)}
              </text>
            </g>
          ))}
          {xTicks.map((m) => (
            <text key={m} x={x(m)} y={H - 6} textAnchor="middle" className="fill-neutral-500" fontSize={10}>
              {m}′
            </text>
          ))}

          {series.map((s) => (
            <path key={s.label} d={path(s.frames)} fill="none" stroke={s.color} strokeWidth={2} strokeLinejoin="round" />
          ))}

          {hover != null && (
            <g pointerEvents="none">
              <line x1={x(hover)} x2={x(hover)} y1={PAD.top} y2={PAD.top + PLOT_H} stroke="#a3a3a3" strokeWidth={1} />
              {series.map((s) => {
                const f = at(s, hover);
                return f ? (
                  <circle key={s.label} cx={x(f.minute)} cy={y(f.currentGold)} r={4} fill={s.color} stroke="#171717" strokeWidth={2} />
                ) : null;
              })}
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

        {hover != null && (
          <div
            className="pointer-events-none absolute top-0 rounded-lg border border-neutral-700 bg-neutral-900/95 px-3 py-2 text-xs shadow-lg tabular-nums"
            style={{
              left: `${(x(hover) / W) * 100}%`,
              transform: x(hover) > W / 2 ? 'translateX(calc(-100% - 8px))' : 'translateX(8px)',
            }}
          >
            <div className="font-semibold text-neutral-200">{hover}. minuta</div>
            {series.map((s) => {
              const f = at(s, hover);
              return (
                <div key={s.label} className="flex items-center gap-1.5 text-neutral-400">
                  <span className="inline-block h-2 w-2 rounded-full" style={{ background: s.color }} />
                  {s.label}: {f ? `${f.currentGold.toLocaleString('pl-PL')} w kieszeni · ${f.totalGold.toLocaleString('pl-PL')} łącznie` : '–'}
                </div>
              );
            })}
          </div>
        )}
      </div>
    </div>
  );
}

