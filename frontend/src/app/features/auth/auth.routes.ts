import { Routes } from '@angular/router';
import { LoginComponent } from './components/login.component';
import { CallbackComponent } from './components/callback.component';

export const AUTH_ROUTES: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'callback', component: CallbackComponent },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];
