import type { MatchHistory, PlayerProfile } from '@/types/summoner';
import type { LaneComparison, MatchDetails, MatchTimeline, TeamStats } from '@/types/match';

const url = "https://mobaaapp-production.up.railway.app/api"

export async function getStats() {
  if (!url) return null;
  const req = await fetch(`${url}/stats/get`, { cache: "no-store" });
  const res = await req.json();
  return res.data ?? res;
}

export async function getPlayer(gameName: string, tagLine: string): Promise<PlayerProfile | null> {
  if (!url) return null;
  const req = await fetch(`${url}/player/get/${gameName}/${tagLine}`, { cache: "no-store" });
  const res = await req.json();
  return res.data ?? res;
}

export async function getMatches(puuid: string, page = 1, pageSize = 20): Promise<MatchHistory | null> {
  if (!url) return null;
  const req = await fetch(`${url}/player/${puuid}/matches?page=${page}&pageSize=${pageSize}`, { cache: "no-store" });
  return req.json();
}
export async function getChampion(name: string, position:string) {
  if (!url) return null;
  const req = await fetch(`${url}/champion/${encodeURIComponent(name)}/${encodeURIComponent(position)}`, { cache: "no-store" });
  return req.json();
}
export async function getChampionPositions(name: string) {
  if (!url) return null;
  const req = await fetch(`${url}/champion/${encodeURIComponent(name)}`, { cache: "no-store" });
  return req.json();
}
export async function searchChampions(query: string, signal?: AbortSignal) {
  if (!url) return null;
  const req = await fetch(`${url}/champion/search/${encodeURIComponent(query)}`, { cache: "no-store", signal });
  if (!req.ok) return null;
  const res = await req.json();
  return (res?.data ?? null) as { championId: number; championName: string; mainPosition: string }[] | null;
}

async function safeGet<T>(path: string, signal?: AbortSignal): Promise<T | null> {
  try {
    const req = await fetch(`${url}${path}`, { cache: "no-store", signal });
    const text = await req.text();
    if (!req.ok || !text) return null;
    const res = JSON.parse(text);
    return (res?.data ?? null) as T | null;
  } catch {
    return null;
  }
}

export function getLaneComparison(matchId: string, puuid: string, signal?: AbortSignal) {
  return safeGet<LaneComparison>(
    `/match/${encodeURIComponent(matchId)}/lane/${encodeURIComponent(puuid)}`,
    signal,
  );
}

export function getTeamStats(matchId: string, signal?: AbortSignal) {
  return safeGet<TeamStats[]>(`/match/${encodeURIComponent(matchId)}/teams`, signal);
}

export function getMatchTimeline(matchId: string, signal?: AbortSignal) {
  return safeGet<MatchTimeline>(`/match/${encodeURIComponent(matchId)}/timeline`, signal);
}

export function getMatchDetails(matchId: string, signal?: AbortSignal) {
  return safeGet<MatchDetails>(`/match/${encodeURIComponent(matchId)}`, signal);
}

export interface PlayerSearchHit {
  puuid: string;
  gameName: string;
  tagLine: string;
  championId: number;
  championName: string;
  games: number;
}

export interface RandomPlayer {
  gameName: string;
  tagLine: string;
}

export async function getRandomPlayer(): Promise<RandomPlayer> {
  const req = await fetch(`${url}/known-player/random`, { cache: "no-store" });
  if (!req.ok) {
    if (req.status === 404) throw new Error('Brak graczy do wylosowania.');
    throw new Error('Nie udało się wylosować gracza.');
  }
  return req.json();
}

export async function searchPlayers(query: string, signal?: AbortSignal): Promise<PlayerSearchHit[]> {
  const res = await safeGet<PlayerSearchHit[]>(`/player/search?q=${encodeURIComponent(query)}`, signal);
  return res ?? [];
}
