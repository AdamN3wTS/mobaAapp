import { Suspense } from "react";
import { getStats } from "@/lib/api";
import { getDdVersion } from "@/lib/ddragon";
import TierListClient from "./TierListClient";

async function TierListWrapper() {
  const statsData = await getStats();
  const patchVersion = await getDdVersion();

  return <TierListClient championsData={statsData} version={patchVersion} />;
}

export default function ChampionPage() {
  return (
    <Suspense 
      fallback={
        <div className="flex min-h-screen items-center justify-center bg-neutral-950 text-neutral-500">
          Ładowanie statystyk...
        </div>
      }
    >
      <TierListWrapper />
    </Suspense>
  );
}