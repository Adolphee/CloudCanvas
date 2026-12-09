export interface Profile {
  id: string;
  displayName: string;
  email: string;
  avatarUrl: string | null;
  bio: string;
}

export type ProfileUpdate = Pick<Profile, 'displayName' | 'bio'>;