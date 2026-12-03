import Link from 'next/link';
import ChampionIcon from '@/components/ChampionIcon';
import GoldDiffChart from '@/components/GoldDiffChart';
import LaneComparison from '@/components/LaneComparison';
import ObjectiveTimeline from '@/components/ObjectiveTimeline';
import SkillGrid from '@/components/SkillGrid';
import TeamStats from '@/components/TeamStats';
import BuildTimeline from '@/components/match/BuildTimeline';
import GoldSources from '@/components/match/GoldSources';
import KillMap from '@/components/match/KillMap';
import PocketGoldChart from '@/components/match/PocketGoldChart';
import { TEAM_COLORS } from '@/lib/objectives';
import Scoreboard from '@/components/match/Scoreboard';
import { getLaneComparison, getMatchDetails, getMatchTimeline, getTeamStats } from '@/lib/api';
import { getDdChampionSpells, getDdData, getDdVersionForPatch } from '@/lib/ddragon';
import type { MatchParticipantDetail } from '@/types/match';

interface MatchPageProps {
  params: Promise<{ matchId: string; puuid: string }>;
}
export const instant = false;

const QUEUES: Record<number, string> = {
  420: 'Ranked Solo',
  440: 'Ranked Flex',
  400: 'Normal Draft',
  430: 'Normal Blind',
  450: 'ARAM',
  490: 'Quickplay',
  1700: 'Arena',
};

const duration = (s: number) => `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;

export default async function MatchPage({ params }: MatchPageProps) {
  const { matchId: rawId, puuid: rawPuuid } = await params;
  const matchId = decodeURIComponent(rawId);
  const puuid = decodeURIComponent(rawPuuid);

  const details = await getMatchDetails(matchId);
  if (!details) {
    return (
      <main className="min-h-screen bg-neutral-950 p-8 text-white">
        <div className="mx-auto max-w-5xl rounded-2xl border border-neutral-800 bg-neutral-900 p-8 text-neutral-400">
          Nie udało się wczytać meczu {matchId}.
        </div>
      </main>
    );
  }

  const me = details.participants.find((p) => p.puuid === puuid);
  const version = await getDdVersionForPatch(details.patch);
  const [lane, teams, timeline, dd, championSpells] = await Promise.all([
    me ? getLaneComparison(matchId, puuid) : Promise.resolve(null),
    getTeamStats(matchId),
    getMatchTimeline(matchId),
    getDdData(version),
    me ? getDdChampionSpells(version, me.championName) : Promise.resolve([]),
  ]);

  const myTeamId = me?.teamId;
  const opponent = me?.teamPosition
    ? details.participants.find((p) => p.teamPosition === me.teamPosition && p.teamId !== me.teamId)
    : undefined;
  const played = new Date(details.playedAt).toLocaleString('pl-PL', { dateStyle: 'medium', timeStyle: 'short' });

  return (
    <main className="min-h-screen bg-neutral-950 p-4 text-white sm:p-8">
      <div className="mx-auto max-w-5xl rounded-2xl border border-neutral-800 bg-neutral-900 p-6 shadow-2xl sm:p-8">
        {me && (
          <Link
            href={`/summoner/${encodeURIComponent(me.gameName)}/${encodeURIComponent(me.tagLine)}`}
            className="text-sm text-neutral-400 hover:text-white"
          >
            ← {me.gameName}#{me.tagLine}
          </Link>
        )}

        <header className="mt-4 flex flex-col items-center gap-5 text-center sm:flex-row sm:text-left">
          {me && <ChampionIcon championId={me.championId} name={me.championName} size={80} className="rounded-2xl" />}
          <div className="flex-1">
            <h1 className={`text-3xl font-bold ${me?.isWin ? 'text-blue-400' : 'text-red-400'}`}>
              {me ? (me.isWin ? 'Zwycięstwo' : 'Porażka') : 'Mecz'}
              {me && <span className="ml-3 text-xl font-medium text-neutral-300">{me.championName}</span>}
            </h1>
            <p className="mt-1 text-sm text-neutral-400">
              {QUEUES[details.queueId] ?? 'Inny tryb'} · {duration(details.durationSeconds)} · {played} · patch {details.patch}
            </p>
          </div>
          {me && (
            <div className="text-center">
              <div className="text-2xl font-bold tabular-nums">
                {me.kills} / <span className="text-red-400">{me.deaths}</span> / {me.assists}
              </div>
              <div className="text-xs text-neutral-400">
                {((me.kills + me.assists) / Math.max(me.deaths, 1)).toFixed(2)} KDA · {me.killParticipation.toFixed(0)}% KP
              </div>
            </div>
          )}
        </header>

        <nav className="sticky top-0 z-20 -mx-6 mt-6 flex gap-1 overflow-x-auto border-b border-neutral-800 bg-neutral-900/90 px-6 py-2 backdrop-blur sm:-mx-8 sm:px-8">
          {[
            ['scoreboard', 'Wyniki', true],
            ['my-game', 'Twoja gra', Boolean(me && details.hasTimeline)],
            ['lane', 'Linia', Boolean(lane)],
            ['teams', 'Drużyny', Boolean(teams?.length)],
            ['gold-diff', 'Złoto', Boolean(timeline?.hasTimeline)],
            ['objectives', 'Obiektywy', Boolean(timeline?.hasTimeline)],
            ['pocket-gold', 'Kieszeń', Boolean(me && me.goldFrames.length > 1)],
            ['gold-sources', 'Źródła złota', Boolean(me?.goldBreakdown)],
            ['kill-map', 'Mapa', details.hasTimeline],
            ['skills', 'Umiejętności', Boolean(me?.skillOrder)],
            ['purchases', 'Zakupy', Boolean(me && me.itemPurchases.length > 0)],
          ]
            .filter(([, , show]) => show)
            .map(([id, label]) => (
              <a
                key={id as string}
                href={`#${id}`}
                className="shrink-0 rounded-lg px-3 py-1 text-sm text-neutral-400 transition-colors hover:bg-neutral-800 hover:text-white"
              >
                {label}
              </a>
            ))}
        </nav>

        {!details.hasTimeline && (
          <p className="mt-6 rounded-lg bg-neutral-800/60 px-4 py-2 text-sm text-neutral-400">
            Ten mecz nie ma jeszcze danych z timeline (wykres złota, mapa, zakupy). Spróbuj odświeżyć za chwilę.
          </p>
        )}

        <Section id="scoreboard" title="Tablica wyników">
          <Scoreboard
            participants={details.participants}
            currentPuuid={puuid}
            durationSeconds={details.durationSeconds}
            version={version}
            dd={dd}
          />
        </Section>

        {me && details.hasTimeline && (
          <Section id="my-game" title="Twoja gra">
            <MyGame me={me} />
          </Section>
        )}

        <div className="grid gap-x-8 lg:grid-cols-2">
          {lane && (
            <Section id="lane" title="Porównanie na linii">
              <LaneComparison data={lane} />
            </Section>
          )}
          {teams && teams.length > 0 && (
            <Section id="teams" title="Statystyki drużyn">
              <TeamStats teams={teams} myTeamId={myTeamId} />
            </Section>
          )}
        </div>

        {timeline?.hasTimeline && (
          <>
            <Section id="gold-diff" title="Różnica złota">
              <GoldDiffChart points={timeline.goldDiff} myTeamId={myTeamId} />
            </Section>
            <Section id="objectives" title="Obiektywy">
              <ObjectiveTimeline events={timeline.objectives} durationSeconds={timeline.durationSeconds} myTeamId={myTeamId} />
            </Section>
          </>
        )}

        {me && me.goldFrames.length > 1 && (
          <Section id="pocket-gold" title="Złoto w kieszeni">
            <PocketGoldChart
              mine={{ label: `Ty (${me.championName})`, color: TEAM_COLORS.mine, frames: me.goldFrames }}
              theirs={
                opponent && opponent.goldFrames.length > 1
                  ? { label: opponent.championName, color: TEAM_COLORS.theirs, frames: opponent.goldFrames }
                  : undefined
              }
            />
          </Section>
        )}

        {me?.goldBreakdown && (
          <Section id="gold-sources" title="Skąd złoto">
            <GoldSources mine={me.goldBreakdown} theirs={opponent?.goldBreakdown} theirLabel={opponent?.championName} />
          </Section>
        )}

        {details.hasTimeline && (
          <Section id="kill-map" title="Mapa zabójstw">
            <KillMap
              kills={details.kills}
              teamfights={details.teamfights}
              participants={details.participants}
              currentPuuid={puuid}
              version={version}
            />
          </Section>
        )}

        {me?.skillOrder && (
          <Section id="skills" title="Kolejność umiejętności">
            <SkillGrid
              levels={[...me.skillOrder].map((skill) => ({ skill, derived: false }))}
              spells={championSpells}
              version={version}
            />
          </Section>
        )}

        {me && me.itemPurchases.length > 0 && (
          <Section id="purchases" title="Zakupy">
            <BuildTimeline purchases={me.itemPurchases} items={dd.items} version={version} />
          </Section>
        )}
      </div>
    </main>
  );
}

function Section({ id, title, children }: { id: string; title: string; children: React.ReactNode }) {
  return (
    <section id={id} className="mt-10 border-t border-neutral-800 pt-8 motion-safe:animate-fade-in">
      <h2 className="mb-5 text-xl font-semibold">{title}</h2>
      {children}
    </section>
  );
}

function Tile({ label, value, hint }: { label: string; value: string; hint?: string }) {
  return (
    <div className="rounded-xl border border-neutral-800 bg-neutral-800/50 p-3 text-center" title={hint}>
      <div className="text-xl font-bold tabular-nums">{value}</div>
      <div className="mt-1 text-[11px] uppercase tracking-wide text-neutral-400">{label}</div>
    </div>
  );
}

function MyGame({ me }: { me: MatchParticipantDetail }) {
  const v = (n: number | null) => (n == null ? '–' : n.toLocaleString('pl-PL'));
  const isJungle = me.teamPosition === 'JUNGLE';

  return (
    <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
      <Tile label="CS @10 / @15" value={`${v(me.csAt10)} / ${v(me.csAt15)}`} />
      <Tile label="Złoto @10 / @15" value={`${v(me.goldAt10)} / ${v(me.goldAt15)}`} />
      <Tile label="XP @10 / @15" value={`${v(me.xpAt10)} / ${v(me.xpAt15)}`} />
      {isJungle ? (
        <Tile label="Udane ganki" value={v(me.gankKills)} hint="Kille/asysty na liniach przed 14. minutą" />
      ) : (
        <>
          <Tile label="Minuty na linii" value={`${v(me.minutesOnLane)} / 13`} hint="W ilu minutach 2–14 byłeś w strefie swojej linii" />
          <Tile label="Śmierci od ganków" value={v(me.deathsToGanks)} hint="Śmierci na linii przed 14. min z udziałem junglera wroga" />
          <Tile label="Roamy" value={v(me.roamCount)} hint="Kille/asysty na innej linii przed 14. min" />
        </>
      )}
      <Tile label="Wardy" value={`${me.wardsPlaced} / ${me.wardsKilled} / ${me.controlWards}`} hint="Postawione / zniszczone / kontrolne" />
    </div>
  );
}
