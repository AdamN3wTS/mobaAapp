'use client';

import { useEffect, useState } from 'react';
import Link from 'next/link';
import GoldDiffChart from '@/components/GoldDiffChart';
import LaneComparison from '@/components/LaneComparison';
import ObjectiveTimeline from '@/components/ObjectiveTimeline';
import TeamStats from '@/components/TeamStats';
import Skeleton from '@/components/ui/Skeleton';
import { getLaneComparison, getMatchTimeline, getTeamStats } from '@/lib/api';
import type {
  LaneComparison as LaneComparisonData,
  MatchTimeline,
  TeamStats as TeamStatsData,
} from '@/types/match';

export default function MatchDetails({ matchId, puuid }: { matchId: string; puuid: string }) {
  const [lane, setLane] = useState<LaneComparisonData | null>(null);
  const [teams, setTeams] = useState<TeamStatsData[] | null>(null);
  const [timeline, setTimeline] = useState<MatchTimeline | null>(null);
  const [loading, setLoading] = useState(true);
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const ctrl = new AbortController();
    Promise.all([
      getLaneComparison(matchId, puuid, ctrl.signal),
      getTeamStats(matchId, ctrl.signal),
      getMatchTimeline(matchId, ctrl.signal),
    ]).then(([l, t, tl]) => {
      if (ctrl.signal.aborted) return;
      setLane(l);
      setTeams(t);
      setTimeline(tl);
      setLoading(false);
    });
    return () => ctrl.abort();
  }, [matchId, puuid, attempt]);

  const retry = () => {
    setLoading(true);
    setAttempt((a) => a + 1);
  };

  if (loading) {
    return (
      <div className="grid gap-6 lg:grid-cols-2" aria-busy>
        {[0, 1].map((col) => (
          <div key={col} className="space-y-3">
            <Skeleton className="h-5 w-40" />
            <Skeleton className="h-10" />
            {Array.from({ length: 5 }, (_, i) => (
              <Skeleton key={i} className="h-4" />
            ))}
          </div>
        ))}
      </div>
    );
  }
  if (!lane && !teams?.length) {
    return (
      <div className="flex flex-wrap items-center gap-3 text-sm text-neutral-400">
        Nie udało się pobrać statystyk meczu (Riot mógł chwilowo ograniczyć zapytania).
        <button
          type="button"
          onClick={retry}
          className="rounded-lg bg-neutral-800 px-3 py-1.5 text-neutral-200 transition-colors hover:bg-neutral-700"
        >
          Spróbuj ponownie
        </button>
      </div>
    );
  }

  const myTeamId = lane?.player.teamId;

  return (
    <div className="space-y-6 motion-safe:animate-fade-in">
      <div className="flex justify-end">
        <Link
          href={`/match/${encodeURIComponent(matchId)}/${encodeURIComponent(puuid)}`}
          className="rounded-lg bg-blue-500/15 px-3 py-1.5 text-sm text-blue-300 transition-colors hover:bg-blue-500/25"
        >
          Pełne szczegóły meczu →
        </Link>
      </div>
      <div className="grid gap-6 lg:grid-cols-2">
        {lane && (
          <section>
            <h3 className="mb-3 font-semibold text-neutral-200">Porównanie na linii</h3>
            <LaneComparison data={lane} />
          </section>
        )}
        {teams && teams.length > 0 && (
          <section>
            <h3 className="mb-3 font-semibold text-neutral-200">Statystyki drużyn</h3>
            <TeamStats teams={teams} myTeamId={myTeamId} />
          </section>
        )}
      </div>

      {timeline?.hasTimeline && (
        <>
          <section>
            <h3 className="mb-3 font-semibold text-neutral-200">Różnica złota</h3>
            <GoldDiffChart points={timeline.goldDiff} myTeamId={myTeamId} />
          </section>
          <section>
            <h3 className="mb-3 font-semibold text-neutral-200">Obiektywy</h3>
            <ObjectiveTimeline
              events={timeline.objectives}
              durationSeconds={timeline.durationSeconds}
              myTeamId={myTeamId}
            />
          </section>
        </>
      )}
    </div>
  );
}
