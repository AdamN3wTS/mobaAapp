'use client';

import { useEffect, useRef, useState, useSyncExternalStore } from 'react';
import Link from 'next/link';
import { usePathname, useRouter } from 'next/navigation';
import { FaHistory, FaSearch, FaTimes, FaUserCircle } from 'react-icons/fa';
import ChampionIcon from '@/components/ChampionIcon';
import { searchChampions, searchPlayers, type PlayerSearchHit } from '@/lib/api';
import {
  getRecentServerSnapshot,
  getRecentSnapshot,
  removeRecentProfile,
  subscribeRecent,
  type RecentProfile,
} from '@/lib/recentProfiles';

interface ChampionHit {
  championId: number;
  championName: string;
  mainPosition: string;
}

type Option =
  | { kind: 'champion'; hit: ChampionHit }
  | { kind: 'player'; hit: PlayerSearchHit }
  | { kind: 'exact'; gameName: string; tagLine: string }
  | { kind: 'recent'; profile: RecentProfile };

const NAV_LINKS = [
  { href: '/', label: 'Home' },
  { href: '/champion', label: 'Champions' },
];

const MAX_CHAMPIONS = 5;
const MAX_PLAYERS = 6;
const MIN_PLAYER_QUERY = 2;

function Highlight({ text, prefix }: { text: string; prefix: string }) {
  if (!prefix || !text.toLowerCase().startsWith(prefix.toLowerCase())) return <>{text}</>;
  return (
    <>
      <span className="font-semibold text-white">{text.slice(0, prefix.length)}</span>
      <span className="text-neutral-300">{text.slice(prefix.length)}</span>
    </>
  );
}

export default function Navbar() {
  const router = useRouter();
  const pathname = usePathname();
  const [query, setQuery] = useState('');
  const [championHits, setChampionHits] = useState<ChampionHit[]>([]);
  const [playerHits, setPlayerHits] = useState<PlayerSearchHit[]>([]);
  const [searchedFor, setSearchedFor] = useState('');
  const [open, setOpen] = useState(false);
  const [active, setActive] = useState(0);
  const boxRef = useRef<HTMLFormElement>(null);
  const recent = useSyncExternalStore(subscribeRecent, getRecentSnapshot, getRecentServerSnapshot);

  const trimmed = query.trim();
  const isSummonerSearch = trimmed.includes('#');
  const [namePart, ...tagParts] = trimmed.split('#');
  const name = namePart.trim();
  const tag = tagParts.join('#').trim();
  const loading = trimmed !== '' && searchedFor !== trimmed;

  useEffect(() => {
    if (!trimmed) return;
    const controller = new AbortController();
    const timer = setTimeout(async () => {
      const [champs, players] = await Promise.all([
        isSummonerSearch ? Promise.resolve([]) : searchChampions(trimmed, controller.signal).catch(() => null),
        name.length >= MIN_PLAYER_QUERY ? searchPlayers(trimmed, controller.signal) : Promise.resolve([]),
      ]);
      if (controller.signal.aborted) return;
      setChampionHits(champs ?? []);
      setPlayerHits(players);
      setSearchedFor(trimmed);
      setActive(0);
    }, 200);
    return () => {
      clearTimeout(timer);
      controller.abort();
    };
  }, [trimmed, isSummonerSearch, name.length]);

  useEffect(() => {
    const onClick = (e: MouseEvent) => {
      if (boxRef.current && !boxRef.current.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener('mousedown', onClick);
    return () => document.removeEventListener('mousedown', onClick);
  }, []);

  const fresh = searchedFor === trimmed;
  const options: Option[] = [];
  if (!trimmed) {
    recent.forEach((profile) => options.push({ kind: 'recent', profile }));
  } else if (isSummonerSearch) {
    if (name && tag) options.push({ kind: 'exact', gameName: name, tagLine: tag });
    if (fresh)
      playerHits
        .filter((h) => !(h.gameName.toLowerCase() === name.toLowerCase() && h.tagLine.toLowerCase() === tag.toLowerCase()))
        .slice(0, MAX_PLAYERS)
        .forEach((hit) => options.push({ kind: 'player', hit }));
  } else if (fresh) {
    championHits.slice(0, MAX_CHAMPIONS).forEach((hit) => options.push({ kind: 'champion', hit }));
    playerHits.slice(0, MAX_PLAYERS).forEach((hit) => options.push({ kind: 'player', hit }));
  }

  const close = () => {
    setOpen(false);
    setQuery('');
    setActive(0);
  };

  const goToSummoner = (gameName: string, tagLine: string) => {
    close();
    router.push(`/summoner/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}`);
  };

  const goToChampion = (championName: string) => {
    close();
    router.push(`/champion/${encodeURIComponent(championName.toLowerCase())}`);
  };

  const choose = (o: Option) => {
    if (o.kind === 'champion') goToChampion(o.hit.championName);
    else if (o.kind === 'player') goToSummoner(o.hit.gameName, o.hit.tagLine);
    else if (o.kind === 'exact') goToSummoner(o.gameName, o.tagLine);
    else goToSummoner(o.profile.gameName, o.profile.tagLine);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (options[active]) return choose(options[active]);
    if (!trimmed) return;
    if (isSummonerSearch && name && tag) return goToSummoner(name, tag);

    try {
      const data = await searchChampions(trimmed);
      if (data && data.length > 0) goToChampion(data[0].championName);
    } catch {
    }
  };

  const onKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'ArrowDown') {
      e.preventDefault();
      setOpen(true);
      setActive((a) => (options.length ? (a + 1) % options.length : 0));
    } else if (e.key === 'ArrowUp') {
      e.preventDefault();
      setActive((a) => (options.length ? (a - 1 + options.length) % options.length : 0));
    } else if (e.key === 'Escape') {
      setOpen(false);
    }
  };

  const showDropdown = open && (trimmed !== '' || recent.length > 0);
  const firstPlayerIdx = options.findIndex((o) => o.kind === 'player');
  const rowClass = (i: number) =>
    `flex w-full items-center gap-3 px-4 py-2 text-left text-sm transition-colors ${
      i === active ? 'bg-neutral-800 text-white' : 'text-neutral-200 hover:bg-neutral-800/70'
    }`;

  return (
    <header className="sticky top-0 z-50 border-b border-neutral-800 bg-neutral-950/90 backdrop-blur">
      <nav className="mx-auto flex h-14 max-w-7xl items-center gap-4 px-4 sm:px-6">
        <Link href="/" className="text-xl font-extrabold tracking-tight text-blue-500">
          MobaApp
        </Link>

        <ul className="flex items-center gap-1">
          {NAV_LINKS.map((link) => {
            const isActive = link.href === '/' ? pathname === '/' : pathname.startsWith(link.href);
            return (
              <li key={link.href}>
                <Link
                  href={link.href}
                  className={`rounded-lg px-3 py-1.5 text-sm font-medium transition-colors ${
                    isActive ? 'bg-neutral-800 text-white' : 'text-neutral-400 hover:text-white'
                  }`}
                >
                  {link.label}
                </Link>
              </li>
            );
          })}
        </ul>

        <form ref={boxRef} onSubmit={handleSubmit} className="relative ml-auto w-full max-w-sm">
          <div className="flex items-center gap-2 rounded-xl border border-neutral-800 bg-neutral-900 px-3 focus-within:ring-2 focus-within:ring-blue-500">
            <FaSearch className="shrink-0 text-sm text-neutral-500" />
            <input
              type="text"
              value={query}
              onChange={(e) => {
                setQuery(e.target.value);
                setOpen(true);
                setActive(0);
              }}
              onFocus={() => setOpen(true)}
              onKeyDown={onKeyDown}
              placeholder="Champion, nick albo Nick#TAG"
              aria-label="Wyszukaj championa lub gracza"
              role="combobox"
              aria-expanded={showDropdown}
              aria-controls="search-results"
              className="w-full bg-transparent py-2 text-sm text-white placeholder-neutral-500 focus:outline-none"
            />
            {loading && (
              <span className="h-3.5 w-3.5 shrink-0 rounded-full border-2 border-neutral-600 border-t-white motion-safe:animate-spin" />
            )}
          </div>

          {showDropdown && (
            <div
              id="search-results"
              role="listbox"
              className="absolute left-0 right-0 top-full mt-2 max-h-[70vh] overflow-y-auto rounded-xl border border-neutral-800 bg-neutral-900 py-1 shadow-xl motion-safe:animate-fade-in"
            >
              {!trimmed && (
                <p className="flex items-center gap-2 px-4 pb-1 pt-2 text-[11px] uppercase tracking-wide text-neutral-500">
                  <FaHistory /> Ostatnio oglądane
                </p>
              )}

              {options.map((o, i) => {
                const header =
                  trimmed && !isSummonerSearch && i === 0 && o.kind === 'champion' ? 'Championy'
                  : trimmed && i === firstPlayerIdx ? 'Gracze'
                  : null;

                return (
                  <div key={i}>
                    {header && (
                      <p className="px-4 pb-1 pt-2 text-[11px] uppercase tracking-wide text-neutral-500">{header}</p>
                    )}

                    {o.kind === 'champion' && (
                      <button type="button" role="option" aria-selected={i === active} onMouseEnter={() => setActive(i)} onClick={() => choose(o)} className={rowClass(i)}>
                        <ChampionIcon championId={o.hit.championId} name={o.hit.championName} size={28} />
                        <span>
                          <Highlight text={o.hit.championName} prefix={trimmed} />
                        </span>
                      </button>
                    )}

                    {o.kind === 'player' && (
                      <button type="button" role="option" aria-selected={i === active} onMouseEnter={() => setActive(i)} onClick={() => choose(o)} className={rowClass(i)}>
                        <ChampionIcon championId={o.hit.championId} name={o.hit.championName} size={28} className="rounded-full" />
                        <span className="min-w-0 flex-1 truncate">
                          <Highlight text={o.hit.gameName} prefix={name} />
                          <span className="text-neutral-500">#{o.hit.tagLine}</span>
                        </span>
                        <span className="shrink-0 text-xs text-neutral-500">
                          {o.hit.games} {o.hit.games === 1 ? 'mecz' : 'meczów'}
                        </span>
                      </button>
                    )}

                    {o.kind === 'exact' && (
                      <button type="button" role="option" aria-selected={i === active} onMouseEnter={() => setActive(i)} onClick={() => choose(o)} className={rowClass(i)}>
                        <FaSearch className="mx-1.5 shrink-0 text-neutral-500" />
                        <span className="truncate">
                          Szukaj gracza <span className="font-semibold text-white">{o.gameName}</span>
                          <span className="text-neutral-500">#{o.tagLine}</span>
                        </span>
                      </button>
                    )}

                    {o.kind === 'recent' && (
                      <div className={`${rowClass(i)} group`} onMouseEnter={() => setActive(i)}>
                        <button type="button" role="option" aria-selected={i === active} onClick={() => choose(o)} className="flex min-w-0 flex-1 items-center gap-3 text-left">
                          {o.profile.profileIconId != null ? (
                            <img
                              src={`https://raw.communitydragon.org/latest/plugins/rcp-be-lol-game-data/global/default/v1/profile-icons/${o.profile.profileIconId}.jpg`}
                              alt=""
                              width={28}
                              height={28}
                              className="h-7 w-7 rounded-full bg-neutral-800"
                              onError={(e) => (e.currentTarget.style.visibility = 'hidden')}
                            />
                          ) : (
                            <FaUserCircle className="h-7 w-7 text-neutral-600" />
                          )}
                          <span className="truncate">
                            {o.profile.gameName}
                            <span className="text-neutral-500">#{o.profile.tagLine}</span>
                          </span>
                        </button>
                        <button
                          type="button"
                          onClick={() => removeRecentProfile(o.profile)}
                          aria-label={`Usuń ${o.profile.gameName} z ostatnich`}
                          className="rounded p-1 text-neutral-600 opacity-0 transition-opacity hover:text-white group-hover:opacity-100 focus:opacity-100"
                        >
                          <FaTimes />
                        </button>
                      </div>
                    )}
                  </div>
                );
              })}

              {trimmed && fresh && options.length === 0 && (
                <p className="px-4 py-3 text-sm text-neutral-500">
                  Brak wyników. Dla gracza spoza bazy wpisz pełne <span className="text-neutral-300">Nick#TAG</span>.
                </p>
              )}
              {trimmed && !fresh && options.length === 0 && (
                <p className="px-4 py-3 text-sm text-neutral-500">Szukam…</p>
              )}
            </div>
          )}
        </form>
      </nav>
    </header>
  );
}
