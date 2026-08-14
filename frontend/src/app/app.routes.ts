import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES),
  },
  {
    path: 'player',
    loadChildren: () =>
      import('./features/player/player.routes').then((m) => m.PLAYER_ROUTES),
  },
  {
    path: 'playlists',
    loadChildren: () =>
      import('./features/playlists/playlists.routes').then(
        (m) => m.PLAYLISTS_ROUTES
      ),
  },
  {
    path: 'jam-room',
    loadChildren: () =>
      import('./features/jam-room/jam-room.routes').then(
        (m) => m.JAM_ROOM_ROUTES
      ),
  },
  { path: '', redirectTo: 'playlists', pathMatch: 'full' },
  { path: '**', redirectTo: 'playlists' },
];
