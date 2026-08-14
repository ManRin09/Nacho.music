import { Routes } from '@angular/router';
import { PlaylistListComponent } from './components/playlist-list.component';
import { PlaylistDetailComponent } from './components/playlist-detail.component';

export const PLAYLISTS_ROUTES: Routes = [
  { path: '', component: PlaylistListComponent },
  { path: ':id', component: PlaylistDetailComponent },
];
