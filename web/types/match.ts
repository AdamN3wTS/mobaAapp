export interface LanePlayer {
  puuid: string;
  gameName: string;
  tagLine: string;
  championId: number;
  championName: string;
  teamPosition: string;
  teamId: number;
  level: number;
  kills: number;
  deaths: number;
  assists: number;
  kda: number;
  damagePerMinute: number;
  goldPerMinute: number;
  csPerMinute: number;
  visionScore: number;
  visionPerMinute: number;
  laneCsAt10: number;
  csAt10: number | null;
  goldAt10: number | null;
  xpAt10: number | null;
  deathsToGanks: number | null;
  gankKills: number | null;
  roamCount: number | null;
  minutesOnLane: number | null;
}

export interface LaneComparison {
  player: LanePlayer;
  opponent: LanePlayer | null;
}

export interface TeamStats {
  teamId: number;
  isWin: boolean;
  gold: number;
  damage: number;
  kills: number;
  deaths: number;
  assists: number;
  kda: number;
  visionScore: number;
  dragons: number;
  barons: number;
  heralds: number;
  grubs: number;
  atakhans: number;
  towers: number;
  inhibitors: number;
  firstBlood: boolean;
  firstTower: boolean;
  firstDragon: boolean;
  firstBaron: boolean;
  teamfightsWon: number | null;
}

export interface GoldDiffPoint {
  minute: number;
  blueGold: number;
  redGold: number;
  diff: number;
}

export interface ObjectiveEvent {
  type: string;
  subType: string | null;
  teamId: number;
  laneType: string | null;
  timestampMs: number;
}

export interface MatchTimeline {
  hasTimeline: boolean;
  durationSeconds: number;
  goldDiff: GoldDiffPoint[];
  objectives: ObjectiveEvent[];
}

export interface ItemPurchase {
  itemId: number;
  timestampMs: number;
}

export interface MatchParticipantDetail {
  participantNumber: number;
  puuid: string;
  gameName: string;
  tagLine: string;
  championId: number;
  championName: string;
  teamPosition: string;
  teamId: number;
  isWin: boolean;
  level: number;
  kills: number;
  deaths: number;
  assists: number;
  cs: number;
  gold: number;
  damage: number;
  visionScore: number;
  wardsPlaced: number;
  wardsKilled: number;
  controlWards: number;
  turretKills: number;
  killParticipation: number;
  spell1Id: number;
  spell2Id: number;
  keystoneId: number;
  subStyleId: number;
  itemIds: number[];
  skillOrder: string | null;
  itemPurchases: ItemPurchase[];
  csAt10: number | null;
  goldAt10: number | null;
  xpAt10: number | null;
  csAt15: number | null;
  goldAt15: number | null;
  xpAt15: number | null;
  deathsToGanks: number | null;
  gankKills: number | null;
  roamCount: number | null;
  minutesOnLane: number | null;
  goldFrames: GoldFrame[];
  goldBreakdown: GoldBreakdown | null;
}

export interface GoldFrame {
  minute: number;
  totalGold: number;
  currentGold: number;
}

export interface GoldBreakdown {
  kills: number;
  structures: number;
  baron: number;
  farm: number;
  passive: number;
  total: number;
}

export interface KillEvent {
  timestampMs: number;
  killerId: number;
  victimId: number;
  assistIds: number[];
  x: number;
  y: number;
  bounty: number;
  shutdownBounty: number;
}

export interface Teamfight {
  startMs: number;
  endMs: number;
  blueKills: number;
  redKills: number;
  winnerTeamId: number | null;
  x: number;
  y: number;
}

export interface MatchDetails {
  matchId: string;
  queueId: number;
  patch: string;
  durationSeconds: number;
  playedAt: string;
  hasTimeline: boolean;
  participants: MatchParticipantDetail[];
  kills: KillEvent[];
  teamfights: Teamfight[];
}
