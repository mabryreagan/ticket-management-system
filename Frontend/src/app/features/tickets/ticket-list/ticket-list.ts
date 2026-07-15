
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth.service';
import { Ticket, TicketResponse } from '../ticket.service';
import { ticketPriorityLabels, ticketStatusLabels } from '../ticket.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-ticket-list',
  imports: [ RouterLink, FormsModule],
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

  searchTerm = '';
  selectedStatus: number | null = null;
  selectedPriority: number | null = null;
  selectedAssignment: boolean | null = null;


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

isUser(){
  return this.auth.isUser();
}


searchTickets() {
  this.isLoading.set(true);

  this.ticketService.searchTickets(
    this.searchTerm,
    this.selectedStatus,
    this.selectedPriority,
    this.selectedAssignment
  ).subscribe({
    next: response => {
      this.tickets.set(response);
      this.errorMessage.set('');
      this.isLoading.set(false);
    },
    error: () => {
      this.errorMessage.set('Could not search tickets.');
      this.isLoading.set(false);
    },
  });
}

clearSearch() {
  this.searchTerm = '';
  this.selectedStatus = null;
  this.selectedPriority = null;
  this.selectedAssignment = null;
  this.ngOnInit();
}

}