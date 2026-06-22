import { Component, OnInit, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { ToastService } from '../../core/toast.service';
import { ModalComponent } from '../../shared/modal.component';
import { Transaction, TransactionStage, TransactionSummary } from '../../core/models';

@Component({
  selector: 'app-transaction-detail',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink, ModalComponent],
  templateUrl: './transaction-detail.component.html',
  styleUrl: './transaction-detail.component.css'
})
export class TransactionDetailComponent implements OnInit {
  tx = signal<Transaction | null>(null);
  summary = signal<TransactionSummary | null>(null);
  showSummary = signal(false);
  error = signal<string | null>(null);
  busy = signal(false);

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
        this.summary.set(s);
        this.showSummary.set(true);
        this.busy.set(false);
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
