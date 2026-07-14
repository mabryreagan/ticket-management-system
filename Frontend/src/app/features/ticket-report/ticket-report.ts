import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Report, TicketReportResponse } from '../reports/report.service';
import { ticketPriorityLabels, ticketStatusLabels } from '../tickets/ticket.service';

@Component({
  selector: 'app-ticket-report',
  imports: [DatePipe, RouterLink],
  templateUrl: './ticket-report.html',
  styleUrl: './ticket-report.css',
})
export class TicketReport implements OnInit {
  private reportService = inject(Report);

  report = signal<TicketReportResponse | null>(null);
  errorMessage = signal('');
  isLoading = signal(true);

  statusLabels = ticketStatusLabels;
  priorityLabels = ticketPriorityLabels;

  ngOnInit(): void {
    this.reportService.getTicketReport().subscribe({
      next: response => {
        this.report.set(response);
        this.errorMessage.set('');
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load ticket report.');
        this.isLoading.set(false);
      },
    });
  }
}
