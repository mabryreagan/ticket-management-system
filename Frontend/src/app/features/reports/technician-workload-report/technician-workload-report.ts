import { Component, inject, signal } from '@angular/core';
import { Report, TechnicianWorkloadRow } from '../report.service';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-technician-workload-report',
  imports: [RouterLink],
  templateUrl: './technician-workload-report.html',
  styleUrl: './technician-workload-report.css',
})
export class TechnicianWorkloadReport {
  private reportService = inject(Report);
  private route = inject(ActivatedRoute);

  rows = signal<TechnicianWorkloadRow[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');

  returnToTicketId: number | null = null;

  ngOnInit() {
    this.returnToTicketId = Number(this.route.snapshot.queryParamMap.get('returnToTicketId'));
    this.loadReport();
  }

  loadReport() {
    this.isLoading.set(true);

    this.reportService.getTechnicianWorkloadReport().subscribe({
      next: response => {
        this.rows.set(response);
        this.errorMessage.set('');
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load technician workload report.');
        this.isLoading.set(false);
      },
    });
  }
}