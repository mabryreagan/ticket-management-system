import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export interface TicketResponse {
  id: number;
  title: string;
  description: string;
  createdDate: string;
  priority: number;
  status: number;
  createdByUserId: number | null;
  assignedToUserId: number | null;
}

@Injectable({
  providedIn: 'root',
})
export class Ticket {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:5001/api/Tickets';

  getTickets() {
    return this.http.get<TicketResponse[]>(this.apiUrl);
  }
}