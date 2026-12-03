export const TEAM_COLORS = { mine: '#3b82f6', theirs: '#ef4444' } as const;

const CD = 'https://raw.communitydragon.org/latest';
const MH = `${CD}/plugins/rcp-fe-lol-match-history/global/default`;

type Side = 100 | 200;
const side = (teamId: number): Side => (teamId === 200 ? 200 : 100);

export const objectiveIcon = {
  tower: (t: number) => `${MH}/tower-${side(t)}.png`,
  inhibitor: (t: number) => `${MH}/inhibitor-${side(t)}.png`,
  dragon: (t: number) => `${MH}/dragon-${side(t)}.png`,
  elder: (t: number) => `${MH}/elder-${side(t)}.png`,
  baron: (t: number) => `${MH}/baron-${side(t)}.png`,
  herald: (t: number) => `${MH}/herald-${side(t)}.png`,
  grubs: () => `${MH}/right_icons_grub.png`,
  atakhan: () => `${CD}/game/assets/ux/minimap/icons/atakhan_r.png`,
};

const DRAGON_ELEMENT: Record<string, string> = {
  AIR_DRAGON: 'air',
  EARTH_DRAGON: 'earth',
  FIRE_DRAGON: 'fire',
  WATER_DRAGON: 'water',
};

const DRAGON_NAME: Record<string, string> = {
  AIR_DRAGON: 'Smok Wiatru',
  EARTH_DRAGON: 'Smok Góry',
  FIRE_DRAGON: 'Smok Piekielny',
  WATER_DRAGON: 'Smok Oceanu',
  CHEMTECH_DRAGON: 'Smok Chemtechu',
  HEXTECH_DRAGON: 'Smok Hextechu',
  ELDER_DRAGON: 'Smok Starszy',
};

const TOWER_NAME: Record<string, string> = {
  OUTER_TURRET: 'zewnętrzna',
  INNER_TURRET: 'wewnętrzna',
  BASE_TURRET: 'bazowa',
  NEXUS_TURRET: 'nexusa',
};

const LANE_NAME: Record<string, string> = {
  TOP_LANE: 'top',
  MID_LANE: 'mid',
  BOT_LANE: 'bot',
};

export function eventIcon(type: string, subType: string | null, teamId: number): string {
  switch (type) {
    case 'DRAGON': {
      if (subType === 'ELDER_DRAGON') return objectiveIcon.elder(teamId);
      const el = subType ? DRAGON_ELEMENT[subType] : undefined;
      return el ? `${MH}/${el}-${side(teamId)}.png` : objectiveIcon.dragon(teamId);
    }
    case 'DRAGON_SOUL':
      return objectiveIcon.dragon(teamId);
    case 'BARON_NASHOR':
      return objectiveIcon.baron(teamId);
    case 'RIFTHERALD':
      return objectiveIcon.herald(teamId);
    case 'HORDE':
      return objectiveIcon.grubs();
    case 'ATAKHAN':
      return objectiveIcon.atakhan();
    case 'INHIBITOR_BUILDING':
      return objectiveIcon.inhibitor(teamId);
    default:
      return objectiveIcon.tower(teamId);
  }
}

export function eventLabel(type: string, subType: string | null, laneType: string | null): string {
  const lane = laneType ? LANE_NAME[laneType] : undefined;
  switch (type) {
    case 'DRAGON':
      return (subType && DRAGON_NAME[subType]) || 'Smok';
    case 'DRAGON_SOUL':
      return `Dusza smoka${subType ? ` (${subType})` : ''}`;
    case 'BARON_NASHOR':
      return 'Baron Nashor';
    case 'RIFTHERALD':
      return 'Herold';
    case 'HORDE':
      return 'Larwy';
    case 'ATAKHAN':
      return 'Atakhan';
    case 'INHIBITOR_BUILDING':
      return `Inhibitor${lane ? ` (${lane})` : ''}`;
    case 'TOWER_BUILDING': {
      const kind = subType ? TOWER_NAME[subType] : undefined;
      return `Wieża${kind ? ` ${kind}` : ''}${lane ? ` (${lane})` : ''}`;
    }
    default:
      return type;
  }
}

export const formatTime = (ms: number) => {
  const s = Math.floor(ms / 1000);
  return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;
};
