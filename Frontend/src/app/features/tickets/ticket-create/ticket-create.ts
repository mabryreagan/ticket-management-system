import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Ticket, TicketCreateRequest } from '../ticket.service';

@Component({
  selector: 'app-ticket-create',
  imports: [FormsModule, RouterLink],
  templateUrl: './ticket-create.html',
  styleUrl: './ticket-create.css',
})
export class TicketCreate {
  private ticketService = inject(Ticket);
  private router = inject(Router);

  title = '';
  description = '';
  priority = 0;
  errorMessage = '';

  onSubmit() {
    const request: TicketCreateRequest = {
      title: this.title,
      description: this.description,
      priority: Number(this.priority),
    };

    this.ticketService.createTicket(request).subscribe({
      next: () => {
        this.router.navigate(['/tickets']);
      },
      error: () => {
        this.errorMessage = 'Could not create ticket.';
      },
    });
  }
}