import { Component, inject, OnInit } from '@angular/core';
import { JsonPipe } from '@angular/common';
import { Ticket, TicketResponse } from '../ticket.service';

@Component({
  selector: 'app-ticket-list',
  imports: [JsonPipe],
  templateUrl: './ticket-list.html',
  styleUrl: './ticket-list.css',
})
export class TicketList implements OnInit {
  private ticketService = inject(Ticket);

  tickets: TicketResponse[] = [];
  errorMessage = '';

  ngOnInit(): void {
    this.ticketService.getTickets().subscribe({
      next: response => {
        this.tickets = response;
      },
      error: () => {
        this.errorMessage = 'Could not load tickets.';
      },
    });
  }
}