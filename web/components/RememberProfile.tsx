'use client';

import { useEffect } from 'react';
import { addRecentProfile } from '@/lib/recentProfiles';

export default function RememberProfile({
  gameName,
  tagLine,
  profileIconId,
}: {
  gameName: string;
  tagLine: string;
  profileIconId?: number;
}) {
  useEffect(() => {
    addRecentProfile({ gameName, tagLine, profileIconId });
  }, [gameName, tagLine, profileIconId]);
  return null;
}
