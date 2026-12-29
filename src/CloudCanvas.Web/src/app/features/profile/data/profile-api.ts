import { Injectable, inject } from '@angular/core';
import { HttpClient, httpResource } from '@angular/common/http';
import { UserProfile, ProfileUpdate } from '../domain/profile';

interface ProfileDto {
  id: string;
  display_name: string;
  email: string;
  avatar_url?: string;
  bio?: string;
}

const toProfile = (d: ProfileDto): UserProfile => ({
  id: d.id,
  displayName: d.display_name,
  email: d.email,
  avatarUrl: d.avatar_url ?? null,
  bio: d.bio ?? '',
});

@Injectable({ providedIn: 'root' })
export class ProfileApi {
  private readonly http = inject(HttpClient);

  readonly profile = httpResource<UserProfile>(() => '/api/me/profile', {
    parse: (raw) => toProfile(raw as ProfileDto),
  });

  update(changes: ProfileUpdate) {
    return this.http.put<void>('/api/me/profile', {
      display_name: changes.displayName,
      bio: changes.bio,
    });
  }
}