import { DatePipe,JsonPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink, Router } from '@angular/router';
import { Ticket, TicketResponse } from '../ticket.service';
import { ticketPriorityLabels, ticketStatusLabels } from '../ticket.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-ticket-detail',
  imports: [JsonPipe, RouterLink, DatePipe, FormsModule],
  templateUrl: './ticket-detail.html',
  styleUrl: './ticket-detail.css',
})
export class TicketDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private ticketService = inject(Ticket);

  statusLabels = ticketStatusLabels;
  priorityLabels = ticketPriorityLabels;
  selectedStatus = 0;

  ticket = signal<TicketResponse | null>(null);
  errorMessage = signal('');
  isLoading = signal(true);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.ticketService.getTicketById(id).subscribe({
      next: response => {
        this.ticket.set(response);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load ticket.');
        this.isLoading.set(false);
      },
    });
  }

  deleteTicket(id: number) {
    this.ticketService.deleteTicket(id).subscribe({
      next: () => {
        this.router.navigate(['/tickets']);
      },
      error: () => {
        this.errorMessage.set('Could not delete ticket.');
      },
    });
  }



  updateStatus(id: number) {
    this.ticketService.updateTicketStatus(id, {
    status: Number(this.selectedStatus),
    }).subscribe({
    next: response => {
      this.ticket.set(response);
      this.errorMessage.set('');
    },
    error: () => {
      this.errorMessage.set('Could not update ticket status.');
    },
  });
}



}


