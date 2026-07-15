import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { TicketList } from './features/tickets/ticket-list/ticket-list';
import { TicketDetail } from './features/tickets/ticket-detail/ticket-detail';
import { TicketCreate } from './features/tickets/ticket-create/ticket-create';
import { UserList } from './features/users/user-list/user-list';
import { TicketReport } from './features/ticket-report/ticket-report';
import { TechnicianWorkloadReport } from './features/reports/technician-workload-report/technician-workload-report';


export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'tickets', component: TicketList },
  { path: 'tickets/create', component: TicketCreate },
  { path: 'tickets/:id', component: TicketDetail },
  { path: 'users', component: UserList },
  { path: 'reports/tickets', component: TicketReport },
  {path: 'reports/technician-workload', component: TechnicianWorkloadReport},
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];
