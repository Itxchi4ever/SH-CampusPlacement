import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { JobService } from '../../core/services/job';

@Component({
  selector: 'app-jobs',
  imports: [RouterLink, DatePipe],
  templateUrl: './jobs.html',
  styleUrl: './jobs.css',
})
export class Jobs implements OnInit {

  jobs: any[] = [];
  loading = true;
  error = '';

  constructor(
    private jobService: JobService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    console.log('Jobs component initialized');

    this.jobService.getJobs().subscribe({
      next: (data) => {
        console.log('API DATA RECEIVED:', data);

        this.jobs = data;
        this.loading = false;

        this.cdr.detectChanges();

        console.log('Loading state:', this.loading);
      },
      error: (err) => {
        console.error('API ERROR:', err);

        this.error = 'Unable to load jobs.';
        this.loading = false;

        this.cdr.detectChanges();
      }
    });
  }
}
