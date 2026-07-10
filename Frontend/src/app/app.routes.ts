import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { TicketList } from './features/tickets/ticket-list/ticket-list';
import { TicketDetail } from './features/tickets/ticket-detail/ticket-detail';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'tickets', component: TicketList },
  { path: 'tickets/:id', component: TicketDetail },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];

