import Skeleton from '@/components/ui/Skeleton';

export default function Loading() {
  return (
    <main className="min-h-screen bg-neutral-950 p-4 text-white sm:p-8" aria-busy>
      <div className="mx-auto max-w-5xl rounded-2xl border border-neutral-800 bg-neutral-900 p-6 shadow-2xl sm:p-8">
        <Skeleton className="h-4 w-40" />
        <div className="mt-6 flex items-center gap-5">
          <Skeleton className="h-20 w-20 rounded-2xl" />
          <div className="flex-1 space-y-2">
            <Skeleton className="h-8 w-64" />
            <Skeleton className="h-4 w-80" />
          </div>
          <Skeleton className="hidden h-10 w-32 sm:block" />
        </div>

        <div className="mt-10 space-y-2 border-t border-neutral-800 pt-8">
          <Skeleton className="mb-4 h-6 w-48" />
          {Array.from({ length: 10 }, (_, i) => (
            <Skeleton key={i} className="h-11" />
          ))}
        </div>

        <div className="mt-10 grid gap-8 border-t border-neutral-800 pt-8 lg:grid-cols-2">
          {[0, 1].map((c) => (
            <div key={c} className="space-y-3">
              <Skeleton className="h-6 w-40" />
              {Array.from({ length: 6 }, (_, i) => (
                <Skeleton key={i} className="h-5" />
              ))}
            </div>
          ))}
        </div>
      </div>
    </main>
  );
}
