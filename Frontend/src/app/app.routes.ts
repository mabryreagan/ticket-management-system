import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { TicketList } from './features/tickets/ticket-list/ticket-list';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'tickets', component: TicketList },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];
