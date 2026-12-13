export default function Skeleton({ className = '' }: { className?: string }) {
  return <div className={`rounded-lg bg-neutral-800/70 motion-safe:animate-pulse ${className}`} aria-hidden />;
}
