import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink, Router } from '@angular/router';
import { Ticket, TicketResponse, TicketAdminUpdateRequest } from '../ticket.service';
import { ticketPriorityLabels, ticketStatusLabels } from '../ticket.service';
import { FormsModule } from '@angular/forms';
import { Auth } from '../../../core/auth.service';

@Component({
  selector: 'app-ticket-detail',
  imports: [ RouterLink, DatePipe, FormsModule],
  templateUrl: './ticket-detail.html',
  styleUrl: './ticket-detail.css',
})
export class TicketDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private ticketService = inject(Ticket);
  private auth = inject(Auth);

  statusLabels = ticketStatusLabels;
  priorityLabels = ticketPriorityLabels;
  selectedStatus = 0;

  adminTitle = '';
  adminDescription = '';
  adminPriority: number | null = null ;
  adminStatus: number | null = null;


  ticket = signal<TicketResponse | null>(null);
  errorMessage = signal('');
  isLoading = signal(true);

  assignUserId: number | null = null;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.ticketService.getTicketById(id).subscribe({
      next: response => {
        this.ticket.set(response);
        this.selectedStatus = response.status;
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load ticket.');
        this.isLoading.set(false);
      },
    });
  }

  deleteTicket(id: number) {
  const confirmed = confirm('Are you sure you want to delete this ticket?');

  if (!confirmed) {
    return;
  }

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

  adminUpdateTicket(id: number) {
  const request: TicketAdminUpdateRequest = {
  title: this.adminTitle,
  description: this.adminDescription,
  priority: this.adminPriority,
  status: this.adminStatus,
};

   
  

  this.ticketService.adminUpdateTicket(id, request).subscribe({
    next: response => {
      this.ticket.set(response);
      this.errorMessage.set('');
    },
    error: () => {
      this.errorMessage.set('Could not update ticket.');
    },
  });


  }
  assignTicket(id: number) {
  if (this.assignUserId == null) {
    this.errorMessage.set('Enter a technician user ID.');
    return;
  }

  this.ticketService.assignTicket(id, {
    assignedToUserId: Number(this.assignUserId),
  }).subscribe({
    next: response => {
      this.ticket.set(response);
      this.errorMessage.set('');
      this.assignUserId = null;
    },
    error: () => {
      this.errorMessage.set('Could not assign ticket.');
    },
  });




}
isAdmin() {
  return this.auth.isAdmin();
}
isTech() {
  return this.auth.isTech();
}
}

