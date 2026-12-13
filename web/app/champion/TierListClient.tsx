"use client";

import React, { useMemo, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { computeTiers } from "../../components/TierCalculator"
import { tabClass, tierClass, wrColor } from "@/lib/ui";


const ROLES = ["All Roles", "Top", "Jungle", "Mid", "ADC", "Support"];

const roleMapping: Record<string, string> = {
  "Top": "TOP",
  "Jungle": "JUNGLE",
  "Mid": "MIDDLE",
  "ADC": "BOTTOM",
  "Support": "UTILITY"
};

const roleToSlug: Record<string, string> = {
  TOP: "top",
  JUNGLE: "jungle",
  MIDDLE: "mid",
  BOTTOM: "adc",
  UTILITY: "support"
};

const getChampionHref = (champ: any) => {
  const name = encodeURIComponent(String(champ.championName).toLowerCase());
  const role = roleToSlug[champ.teamPosition] ?? String(champ.teamPosition || "").toLowerCase();
  return `/champion/${name}/${role}`;
};

type SortKey = "championName" | "score" | "winRate" | "pickRate" | "banRate" | "games";
type SortDir = "asc" | "desc";

const COLUMNS: { key: SortKey; label: string; align: "left" | "center" | "right" }[] = [
  { key: "championName", label: "Champion", align: "left" },
  { key: "score", label: "Tier", align: "center" },
  { key: "winRate", label: "Win Rate", align: "right" },
  { key: "pickRate", label: "Pick Rate", align: "right" },
  { key: "banRate", label: "Ban Rate", align: "right" },
  { key: "games", label: "Matches", align: "right" }
];

interface TierListClientProps {
  championsData: any;
  version: string;
}

export default function TierListClient({ championsData, version }: TierListClientProps) {
  const router = useRouter();
  const [activeRole, setActiveRole] = useState("All Roles");
  const [sortKey, setSortKey] = useState<SortKey>("score");
  const [sortDir, setSortDir] = useState<SortDir>("desc");

  const mergedData = useMemo(() => {
    const allStats = Array.isArray(championsData?.statsPositions)
      ? championsData.statsPositions.flatMap((pos: any) =>
          Array.isArray(pos.stats)
            ? pos.stats.map((stat: any) => ({ ...stat, teamPosition: pos.teamPosition }))
            : []
        )
      : [];

    const bans = Array.isArray(championsData?.statsBans) ? championsData.statsBans : [];
    const banMap = new Map<number | string, number>(
      bans.map((b: any) => [b.championId, b.banRate])
    );

    const merged = allStats.map((stat: any) => ({
      ...stat,
      banRate: banMap.has(stat.championId) ? banMap.get(stat.championId) : null
    }));

    return computeTiers(merged);
  }, [championsData]);

  const sortedData = useMemo(() => {
    const filtered =
      activeRole === "All Roles"
        ? mergedData
        : mergedData.filter((c: any) => c.teamPosition === roleMapping[activeRole]);

    const dir = sortDir === "asc" ? 1 : -1;

    return [...filtered].sort((a: any, b: any) => {
      const va = a[sortKey];
      const vb = b[sortKey];

      const aEmpty = va === null || va === undefined;
      const bEmpty = vb === null || vb === undefined;
      if (aEmpty && bEmpty) return 0;
      if (aEmpty) return 1;
      if (bEmpty) return -1;

      if (sortKey === "championName") {
        return String(va).localeCompare(String(vb)) * dir;
      }
      return (Number(va) - Number(vb)) * dir;
    });
  }, [mergedData, activeRole, sortKey, sortDir]);

  const handleSort = (key: SortKey) => {
    if (key === sortKey) {
      setSortDir((d) => (d === "asc" ? "desc" : "asc"));
    } else {
      setSortKey(key);
      setSortDir(key === "championName" ? "asc" : "desc");
    }
  };

  const SortIcon = ({ col }: { col: SortKey }) => {
    if (col !== sortKey) return <span className="text-neutral-600 ml-1">↕</span>;
    return <span className="text-blue-400 ml-1">{sortDir === "asc" ? "▲" : "▼"}</span>;
  };

  const renderHeader = (key: SortKey) => {
    const col = COLUMNS.find((c) => c.key === key)!;
    return (
      <th
        key={key}
        onClick={() => handleSort(key)}
        className={`px-4 py-3 font-semibold cursor-pointer select-none hover:text-neutral-100 transition-colors ${
          col.align === "right" ? "text-right" : col.align === "center" ? "text-center" : "text-left"
        } ${sortKey === key ? "text-neutral-100" : ""}`}
      >
        <span className="inline-flex items-center">
          {col.label}
          <SortIcon col={key} />
        </span>
      </th>
    );
  };

  return (
    <main className="min-h-screen bg-neutral-950 text-neutral-200 p-4 sm:p-8">
      <div className="max-w-6xl mx-auto">

        <div className="mb-8">
          <h1 className="text-3xl font-extrabold tracking-tight text-white mb-6">Tier List</h1>

          <div className="flex flex-wrap items-center gap-4 bg-neutral-900 p-4 rounded-2xl border border-neutral-800 shadow-xl">
            <div className="flex flex-wrap gap-2">
              {ROLES.map((role) => (
                <button
                  key={role}
                  onClick={() => setActiveRole(role)}
                  className={tabClass(activeRole === role)}
                >
                  {role}
                </button>
              ))}
            </div>

            <div className="ml-auto flex gap-3 text-sm text-neutral-400 items-center">
              <span>Patch: <strong className="text-white">{version}</strong></span>
            </div>
          </div>
        </div>

        <div className="bg-neutral-900 rounded-2xl border border-neutral-800 shadow-xl overflow-hidden">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-left">
              <thead className="text-xs text-neutral-500 uppercase tracking-wide bg-neutral-950/60 border-b border-neutral-800">
                <tr>
                  <th className="px-4 py-3 font-semibold">#</th>
                  {renderHeader("championName")}
                  {renderHeader("score")}
                  {renderHeader("winRate")}
                  {renderHeader("pickRate")}
                  {renderHeader("banRate")}
                  {renderHeader("games")}
                </tr>
              </thead>
              <tbody>
                {sortedData.map((champ: any, index: number) => {
                  const avatarUrl = `https://ddragon.leagueoflegends.com/cdn/${version}/img/champion/${champ.championName}.png`;
                  const href = getChampionHref(champ);

                  const formattedPosition = champ.teamPosition
                    ? champ.teamPosition.charAt(0) + champ.teamPosition.slice(1).toLowerCase()
                    : "";

                  return (
                    <tr
                      key={`${champ.championId}-${champ.teamPosition}`}
                      onClick={() => router.push(href)}
                      className="border-b border-neutral-800/70 last:border-0 hover:bg-neutral-800/50 transition-colors cursor-pointer"
                    >
                      <td className="px-4 py-3 text-neutral-500 font-medium tabular-nums">
                        {index + 1}
                      </td>
                      <td className="px-4 py-3">
                        <Link
                          href={href}
                          onClick={(e) => e.stopPropagation()}
                          className="flex items-center gap-3 group"
                        >
                          <img
                            src={avatarUrl}
                            alt={champ.championName}
                            className="w-10 h-10 rounded-lg border border-neutral-700"
                            onError={(e) => {
                              (e.target as HTMLImageElement).src = "https://raw.communitydragon.org/latest/plugins/rcp-be-lol-game-data/global/default/v1/profile-icons/0.jpg";
                            }}
                          />
                          <div>
                            <div className="font-semibold text-base text-neutral-100 group-hover:text-blue-300 transition-colors">
                              {champ.championName}
                            </div>
                            <div className="text-xs text-neutral-500">{formattedPosition}</div>
                          </div>
                        </Link>
                      </td>
                      <td className="px-4 py-3 text-center">
                        {champ.tier ? (
                          <span
                            className={`inline-flex min-w-9 justify-center rounded-md px-2 py-0.5 text-sm font-bold ${tierClass(champ.tier)}`}
                            title={`Wynik: ${champ.score.toFixed(2)}`}
                          >
                            {champ.tier}
                          </span>
                        ) : (
                          <span
                            className={`inline-flex min-w-9 justify-center rounded-md px-2 py-0.5 text-sm font-bold ${tierClass(null)}`}
                            title="Za mało gier, żeby wiarygodnie ocenić"
                          >
                            ?
                          </span>
                        )}
                      </td>
                      <td className={`px-4 py-3 text-right font-semibold tabular-nums ${champ.winRate ? wrColor(champ.winRate * 100) : "text-neutral-600"}`}>
                        {champ.winRate ? `${(champ.winRate * 100).toFixed(2)}%` : "-"}
                      </td>
                      <td className="px-4 py-3 text-right tabular-nums text-neutral-300">
                        {champ.pickRate ? `${(champ.pickRate * 100).toFixed(2)}%` : "-"}
                      </td>
                      <td className="px-4 py-3 text-right tabular-nums text-neutral-300">
                        {champ.banRate ? `${(champ.banRate * 100).toFixed(2)}%` : "-"}
                      </td>
                      <td className="px-4 py-3 text-right tabular-nums text-neutral-500">
                        {champ.games ? champ.games.toLocaleString() : "-"}
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </main>
  );
}