export interface RecentProfile {
  gameName: string;
  tagLine: string;
  profileIconId?: number;
}

const KEY = 'mobaapp:recent-profiles';
const MAX = 6;
export const RECENT_EVENT = 'mobaapp:recent-profiles-changed';

const same = (a: RecentProfile, b: RecentProfile) =>
  a.gameName.toLowerCase() === b.gameName.toLowerCase() && a.tagLine.toLowerCase() === b.tagLine.toLowerCase();

export function getRecentProfiles(): RecentProfile[] {
  if (typeof window === 'undefined') return [];
  try {
    const raw = JSON.parse(localStorage.getItem(KEY) ?? '[]');
    return Array.isArray(raw) ? (raw as RecentProfile[]).filter((p) => p?.gameName && p?.tagLine) : [];
  } catch {
    return [];
  }
}

export function addRecentProfile(profile: RecentProfile) {
  if (typeof window === 'undefined') return;
  const list = [profile, ...getRecentProfiles().filter((p) => !same(p, profile))].slice(0, MAX);
  localStorage.setItem(KEY, JSON.stringify(list));
  window.dispatchEvent(new Event(RECENT_EVENT));
}

export function removeRecentProfile(profile: RecentProfile) {
  if (typeof window === 'undefined') return;
  localStorage.setItem(KEY, JSON.stringify(getRecentProfiles().filter((p) => !same(p, profile))));
  window.dispatchEvent(new Event(RECENT_EVENT));
}

const EMPTY: RecentProfile[] = [];
let cachedRaw: string | null = null;
let cached: RecentProfile[] = EMPTY;

export function getRecentSnapshot(): RecentProfile[] {
  const raw = localStorage.getItem(KEY);
  if (raw !== cachedRaw) {
    cachedRaw = raw;
    cached = getRecentProfiles();
  }
  return cached;
}

export const getRecentServerSnapshot = () => EMPTY;

export function subscribeRecent(callback: () => void) {
  window.addEventListener(RECENT_EVENT, callback);
  window.addEventListener('storage', callback);
  return () => {
    window.removeEventListener(RECENT_EVENT, callback);
    window.removeEventListener('storage', callback);
  };
}
