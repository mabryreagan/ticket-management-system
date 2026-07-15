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
  createdByUserName: string | null;
  assignedToUserId: number | null;
  assignedToUserName: string | null;
}

export interface TicketAdminUpdateRequest {
  title?: string;
  description?: string;
  priority?: number | null;
  status?: number | null;
  assignedToUserId?: number | null;
}

export const ticketStatusLabels: Record<number, string> = {
  0: 'Open',
  1: 'In Progress',
  2: 'Resolved',
  3: 'Closed',
};

export const ticketPriorityLabels: Record<number, string> = {
  0: 'Low',
  1: 'Medium',
  2: 'High',
  3: 'Critical',
};


export interface TicketCreateRequest {
  title: string;
  description: string;
  priority: number;
}

export interface TicketUpdateStatusRequest {
  status: number;
}

export interface TicketAssignRequest {
  assignedToUserId: number;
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

  getTicketById(id: number) {
    return this.http.get<TicketResponse>(`${this.apiUrl}/${id}`);
  }

  createTicket(request: TicketCreateRequest) {
    return this.http.post<TicketResponse>(this.apiUrl, request);
  }

  deleteTicket(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  updateTicketStatus(id: number, request: TicketUpdateStatusRequest) {
  return this.http.patch<TicketResponse>(`${this.apiUrl}/${id}/status`, request);
}

  adminUpdateTicket(id: number, request: TicketAdminUpdateRequest) {
  return this.http.patch<TicketResponse>(`${this.apiUrl}/${id}/admin`, request);
}

assignTicket(id: number, request: TicketAssignRequest) {
  return this.http.patch<TicketResponse>(`${this.apiUrl}/${id}/assign`, request);
}


searchTickets(
  term?: string,
  status?: number | null,
  priority?: number | null,
  isAssigned?: boolean | null
) {
  const params: Record<string, string> = {};

  if (term && term.trim() !== '') {
    params['term'] = term;
  }

  if (status !== null && status !== undefined) {
    params['status'] = String(status);
  }

  if (priority !== null && priority !== undefined) {
    params['priority'] = String(priority);
  }

  if (isAssigned !== null && isAssigned !== undefined) {
    params['isAssigned'] = String(isAssigned);
  }

  return this.http.get<TicketResponse[]>(`${this.apiUrl}/search`, { params });
}



}


