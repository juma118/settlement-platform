import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule } from '@angular/material/table';
import { MatDialog } from '@angular/material/dialog';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { ToastService } from '../../core/toast.service';
import { SummaryDialogComponent } from '../../shared/summary-dialog.component';
import { Transaction, TransactionStage } from '../../core/models';

@Component({
  selector: 'app-transaction-detail',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatChipsModule,
    MatTableModule
  ],
  templateUrl: './transaction-detail.component.html',
  styleUrl: './transaction-detail.component.css'
})
export class TransactionDetailComponent implements OnInit {
  private readonly dialog = inject(MatDialog);

  tx = signal<Transaction | null>(null);
  error = signal<string | null>(null);
  busy = signal(false);

  readonly historyColumns = ['transition', 'by', 'comment', 'when'];

  constructor(
    private route: ActivatedRoute,
    private api: ApiService,
    private auth: AuthService,
    private toast: ToastService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.reload(id);
  }

  canAdvance(): boolean {
    return this.auth.hasRole('Admin', 'Agent', 'Seller');
  }

  advance(id: string, stage: TransactionStage): void {
    this.busy.set(true);
    this.api.advanceStage(id, stage).subscribe({
      next: (t) => {
        this.tx.set(t);
        this.busy.set(false);
        this.toast.success(`Moved to ${stage}`);
      },
      error: (err) => {
        const detail = err?.error?.detail ?? 'Could not advance stage.';
        this.error.set(detail);
        this.toast.error(detail);
        this.busy.set(false);
      }
    });
  }

  summarize(id: string): void {
    this.busy.set(true);
    this.api.summarize(id).subscribe({
      next: (s) => {
        this.busy.set(false);
        this.dialog.open(SummaryDialogComponent, { data: s, width: '520px' });
      },
      error: (err) => {
        const detail = err?.error?.detail ?? 'Could not generate summary.';
        this.error.set(detail);
        this.toast.error(detail);
        this.busy.set(false);
      }
    });
  }

  private reload(id: string): void {
    this.api.getTransaction(id).subscribe({
      next: (t) => this.tx.set(t),
      error: (err) => this.error.set(err?.error?.detail ?? 'Transaction not found.')
    });
  }
}
