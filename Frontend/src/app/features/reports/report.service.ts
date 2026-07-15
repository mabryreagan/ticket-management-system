import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export interface TicketReportRow {
  id: number;
  title: string;
  status: number;
  createdDate: string;
  priority: number;
  assignedToUserId: number | null;
  assignedToUserName: string | null;
}

export interface TicketReportResponse {
  reportTitle: string;
  generatedAt: string;
  ticketRows: TicketReportRow[];
}

export interface TechnicianWorkloadRow {
  technicianId: number;
  technicianName: string;
  totalTickets: number;
  openTickets: number;
  inProgressTickets: number;
  resolvedTickets: number;
  closedTickets: number;
}



@Injectable({
  providedIn: 'root',
})
export class Report {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:5001/api/TicketReport';

  getTicketReport() {
    return this.http.get<TicketReportResponse>(this.apiUrl);
  }

  getTechnicianWorkloadReport() {
  return this.http.get<TechnicianWorkloadRow[]>(
    `${this.apiUrl}/technician-workload`
  );
}
}


