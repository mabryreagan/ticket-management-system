import { JsonPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth.service';
import { Ticket, TicketResponse } from '../ticket.service';
import { ticketPriorityLabels, ticketStatusLabels } from '../ticket.service';

@Component({
  selector: 'app-ticket-list',
  imports: [JsonPipe, RouterLink],
  templateUrl: './ticket-list.html',
  styleUrl: './ticket-list.css',
})
export class TicketList implements OnInit {
  private ticketService = inject(Ticket);
  private auth = inject(Auth);
  private router = inject(Router);

  tickets = signal<TicketResponse[]>([]);
  errorMessage = signal('');
  isLoading = signal(true);
  statusLabels = ticketStatusLabels;
  priorityLabels = ticketPriorityLabels;

  ngOnInit(): void {
    this.ticketService.getTickets().subscribe({
      next: response => {
        this.tickets.set(response);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load tickets.');
        this.isLoading.set(false);
      },
    });
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

    isAdmin() {
  return this.auth.isAdmin();
}


}