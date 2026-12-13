export const tabClass = (active: boolean) =>
  `rounded-lg border px-3 py-1.5 text-sm font-medium transition-colors ${
    active
      ? 'border-blue-500/50 bg-blue-500/20 text-blue-300'
      : 'border-transparent bg-neutral-800 text-neutral-400 hover:bg-neutral-700 hover:text-neutral-200'
  }`;

export const wrColor = (wr: number) =>
  wr >= 52 ? 'text-blue-400' : wr <= 48 ? 'text-red-400' : 'text-neutral-200';

export const tierClass = (tier: string | null | undefined) => {
  switch (tier) {
    case 'S+':
      return 'bg-blue-500/30 text-blue-100';
    case 'S':
      return 'bg-blue-500/20 text-blue-200';
    case 'A':
      return 'bg-blue-500/10 text-blue-300';
    case 'B':
      return 'bg-neutral-800 text-neutral-200';
    case 'C':
      return 'bg-neutral-800/60 text-neutral-400';
    case 'D':
      return 'bg-neutral-800/40 text-neutral-500';
    default:
      return 'bg-neutral-800/40 text-neutral-600';
  }
};
