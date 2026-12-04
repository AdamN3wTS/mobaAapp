'use client';

import { useEffect, useRef, useState } from 'react';
import { useRouter } from 'next/navigation';
import { FaRandom, FaSearch } from 'react-icons/fa';
import StatsBoard from '@/components/StatsBoard';
import ChampionIcon from '@/components/ChampionIcon';
import { getRandomPlayer, searchPlayers, type PlayerSearchHit } from '@/lib/api';

const MIN_PLAYER_QUERY = 2;

export default function Page() {
  const router = useRouter();
  const [nickname, setNickname] = useState('');
  const [tagline, setTagline] = useState('');
  const [hits, setHits] = useState<PlayerSearchHit[]>([]);
  const [searchedFor, setSearchedFor] = useState('');
  const [open, setOpen] = useState(false);
  const [active, setActive] = useState(-1);
  const [randomPlayerLoading, setRandomPlayerLoading] = useState(false);
  const [randomPlayerError, setRandomPlayerError] = useState('');
  const boxRef = useRef<HTMLFormElement>(null);

  const name = nickname.trim();
  const tag = tagline.replace('#', '').trim();
  const query = name.length >= MIN_PLAYER_QUERY ? (tag ? `${name}#${tag}` : name) : '';
  const loading = query !== '' && searchedFor !== query;
  const visibleHits = query ? hits : [];
  const showDropdown = open && query !== '' && (loading || visibleHits.length > 0 || searchedFor === query);

  useEffect(() => {
    if (!query) return;
    const controller = new AbortController();
    const timer = setTimeout(async () => {
      const res = await searchPlayers(query, controller.signal).catch(() => []);
      if (controller.signal.aborted) return;
      setHits(res);
      setSearchedFor(query);
      setActive(-1);
    }, 200);
    return () => {
      clearTimeout(timer);
      controller.abort();
    };
  }, [query]);

  useEffect(() => {
    const onClick = (e: MouseEvent) => {
      if (boxRef.current && !boxRef.current.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener('mousedown', onClick);
    return () => document.removeEventListener('mousedown', onClick);
  }, []);

  const goTo = (gameName: string, tagLine: string) => {
    setOpen(false);
    router.push(`/summoner/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}`);
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    if (open && active >= 0 && visibleHits[active]) {
      const h = visibleHits[active];
      goTo(h.gameName, h.tagLine);
      return;
    }
    if (name && tag) goTo(name, tag);
  };

  const handleRandomPlayer = async () => {
    setRandomPlayerLoading(true);
    setRandomPlayerError('');
    try {
      const player = await getRandomPlayer();
      router.push(`/summoner/${encodeURIComponent(player.gameName)}/${encodeURIComponent(player.tagLine)}`);
    } catch (error) {
      setRandomPlayerError(error instanceof Error ? error.message : 'Nie udało się wylosować gracza.');
    } finally {
      setRandomPlayerLoading(false);
    }
  };

  const onKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (!visibleHits.length) return;
    if (e.key === 'ArrowDown') {
      e.preventDefault();
      setOpen(true);
      setActive((a) => (a + 1) % visibleHits.length);
    } else if (e.key === 'ArrowUp') {
      e.preventDefault();
      setActive((a) => (a <= 0 ? visibleHits.length - 1 : a - 1));
    } else if (e.key === 'Escape') {
      setOpen(false);
    }
  };

  return (
    <main className="min-h-screen bg-neutral-950 text-white flex flex-col items-center justify-center p-4">
      <div className="max-w-4xl w-full text-center space-y-8">
        <h1 className="text-5xl font-extrabold text-blue-500 tracking-tight">MobaApp</h1>
        <p className="text-neutral-400 text-lg">Wyszukaj statystyki gracza i historię meczów.</p>
        <form
          ref={boxRef}
          onSubmit={handleSearch}
          className="relative z-20 flex flex-col sm:flex-row gap-3 justify-center bg-neutral-900 p-4 rounded-2xl shadow-xl border border-neutral-800"
        >
          <input
            type="text"
            placeholder="Game Name (np. Faker)"
            value={nickname}
            onChange={(e) => {
              setNickname(e.target.value);
              setOpen(true);
            }}
            onFocus={() => setOpen(true)}
            onKeyDown={onKeyDown}
            autoComplete="off"
            role="combobox"
            aria-expanded={showDropdown}
            aria-controls="landing-player-hits"
            className="flex-1 px-4 py-3 bg-neutral-800 rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 text-white placeholder-neutral-500"
            required
          />
          <input
            type="text"
            placeholder="#Tag (np. KR1)"
            value={tagline}
            onChange={(e) => {
              setTagline(e.target.value);
              setOpen(true);
            }}
            onFocus={() => setOpen(true)}
            onKeyDown={onKeyDown}
            autoComplete="off"
            className="w-full sm:w-32 px-4 py-3 bg-neutral-800 rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 text-white placeholder-neutral-500"
            required
          />
          <button
            type="submit"
            className="bg-blue-600 hover:bg-blue-500 transition-colors px-6 py-3 rounded-xl font-semibold flex items-center justify-center gap-2"
          >
            <FaSearch />
            .GG
          </button>
          <button
            type="button"
            onClick={handleRandomPlayer}
            disabled={randomPlayerLoading}
            className="bg-neutral-700 hover:bg-neutral-600 disabled:cursor-not-allowed disabled:opacity-60 transition-colors px-6 py-3 rounded-xl font-semibold flex items-center justify-center gap-2"
          >
            <FaRandom />
            {randomPlayerLoading ? 'Losowanie...' : 'Losuj'}
          </button>

          {showDropdown && (
            <div
              id="landing-player-hits"
              role="listbox"
              className="absolute left-0 right-0 top-full mt-2 overflow-hidden rounded-2xl border border-neutral-800 bg-neutral-900 py-2 text-left shadow-2xl motion-safe:animate-fade-in"
            >
              <p className="px-4 pb-1 pt-1 text-[11px] uppercase tracking-wide text-neutral-500">Gracze</p>
              {loading && visibleHits.length === 0 && (
                <div className="space-y-2 px-4 py-2">
                  {[0, 1, 2].map((i) => (
                    <div key={i} className="flex items-center gap-3">
                      <div className="h-7 w-7 rounded-full bg-neutral-800 motion-safe:animate-pulse" />
                      <div className="h-3 w-40 rounded bg-neutral-800 motion-safe:animate-pulse" />
                    </div>
                  ))}
                </div>
              )}
              {!loading && visibleHits.length === 0 && (
                <p className="px-4 py-2 text-sm text-neutral-500">
                  Brak graczy w bazie – wpisz pełny nick i tag, żeby wyszukać w Riot.
                </p>
              )}
              {visibleHits.map((h, i) => (
                <button
                  key={h.puuid}
                  type="button"
                  role="option"
                  aria-selected={i === active}
                  onMouseEnter={() => setActive(i)}
                  onClick={() => goTo(h.gameName, h.tagLine)}
                  className={`flex w-full items-center gap-3 px-4 py-2 text-sm transition-colors ${
                    i === active ? 'bg-neutral-800' : 'hover:bg-neutral-800/60'
                  }`}
                >
                  <ChampionIcon championId={h.championId} name={h.championName} size={28} className="rounded-full" />
                  <span className="min-w-0 flex-1 truncate">
                    <span className="font-semibold text-white">{h.gameName.slice(0, name.length)}</span>
                    <span className="text-neutral-300">{h.gameName.slice(name.length)}</span>
                    <span className="text-neutral-500">#{h.tagLine}</span>
                  </span>
                  <span className="shrink-0 text-xs text-neutral-500">
                    {h.games} {h.games === 1 ? 'mecz' : 'meczów'}
                  </span>
                </button>
              ))}
            </div>
          )}
        </form>
        {randomPlayerError && (
          <p role="alert" className="text-sm text-red-400">{randomPlayerError}</p>
        )}

        <StatsBoard />
      </div>
    </main>
  );
}
