export interface UserProfile {
  id: string;
  displayName: string;
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  avatarUrl: string | null;
  bio: string;
}

export type ProfileUpdate = Pick<UserProfile, 'displayName' | 'bio'>;