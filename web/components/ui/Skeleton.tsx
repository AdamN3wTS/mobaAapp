export default function Skeleton({ className = '' }: { className?: string }) {
  return <div className={`rounded-lg bg-neutral-800/70 motion-safe:animate-pulse ${className}`} aria-hidden />;
}

export function SampleBadge({ games, min = 20 }: { games: number; min?: number }) {
  if (games >= min) return null;
  return (
    <span
      className="rounded-md bg-amber-500/15 px-2 py-0.5 text-[11px] font-medium text-amber-300"
      title={`Tylko ${games} gier – wynik może być przypadkowy`}
    >
      mało danych
    </span>
  );
}
