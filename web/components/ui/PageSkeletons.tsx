import Skeleton from '@/components/ui/Skeleton';

export function SummonerSkeleton() {
  return (
    <main className="min-h-screen bg-neutral-950 p-4 text-white sm:p-8" aria-busy>
      <div className="mx-auto max-w-4xl rounded-2xl border border-neutral-800 bg-neutral-900 p-6 shadow-2xl sm:p-8">
        <div className="flex flex-col items-center gap-6 sm:flex-row">
          <Skeleton className="h-24 w-24 shrink-0 rounded-2xl" />
          <div className="w-full flex-1 space-y-3">
            <Skeleton className="mx-auto h-8 w-56 sm:mx-0" />
            <Skeleton className="mx-auto h-4 w-40 sm:mx-0" />
          </div>
          <Skeleton className="h-16 w-44 rounded-xl" />
        </div>

        <div className="mt-10 space-y-3 border-t border-neutral-800 pt-8">
          <Skeleton className="mb-4 h-6 w-48" />
          {Array.from({ length: 8 }, (_, i) => (
            <Skeleton key={i} className="h-20 rounded-xl" />
          ))}
        </div>
      </div>
    </main>
  );
}

export function ChampionSkeleton() {
  return (
    <main className="min-h-screen bg-neutral-950 p-4 text-white sm:p-8" aria-busy>
      <div className="mx-auto max-w-4xl rounded-2xl border border-neutral-800 bg-neutral-900 p-6 shadow-2xl sm:p-8">
        <div className="flex items-center gap-5">
          <Skeleton className="h-20 w-20 shrink-0 rounded-2xl" />
          <div className="flex-1 space-y-2">
            <Skeleton className="h-8 w-48" />
            <Skeleton className="h-4 w-64" />
          </div>
        </div>

        <div className="mt-6 flex gap-2">
          {Array.from({ length: 5 }, (_, i) => (
            <Skeleton key={i} className="h-9 w-20 rounded-lg" />
          ))}
        </div>

        <div className="mt-8 grid grid-cols-2 gap-3 sm:grid-cols-4">
          {Array.from({ length: 4 }, (_, i) => (
            <Skeleton key={i} className="h-20 rounded-xl" />
          ))}
        </div>

        <div className="mt-10 space-y-3 border-t border-neutral-800 pt-8">
          <Skeleton className="h-6 w-40" />
          <Skeleton className="h-32 rounded-xl" />
        </div>

        <div className="mt-10 space-y-3 border-t border-neutral-800 pt-8">
          <Skeleton className="h-6 w-40" />
          {Array.from({ length: 4 }, (_, i) => (
            <Skeleton key={i} className="h-12 rounded-xl" />
          ))}
        </div>
      </div>
    </main>
  );
}
