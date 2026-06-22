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
  template: `
    <a routerLink="/transactions" class="muted">← Back to transactions</a>

    @if (error()) { <p class="error">{{ error() }}</p> }

    @if (tx(); as t) {
      <div class="card">
        <div class="row">
          <h2 style="margin: 0;">{{ t.referenceCode }}</h2>
          <span class="badge {{ t.stage.toLowerCase() }}">{{ t.stage }}</span>
          <span class="spacer"></span>
          <strong>{{ t.amount | currency:'USD':'symbol':'1.0-0' }}</strong>
        </div>
        <p class="muted" style="margin: 0.5rem 0 0;">{{ t.propertyTitle }}</p>
        <div class="row" style="margin-top: 0.5rem; gap: 1.5rem;">
          <span><span class="muted">Buyer:</span> {{ t.buyerName }}</span>
          <span><span class="muted">Seller:</span> {{ t.sellerName }}</span>
          @if (t.agentName) { <span><span class="muted">Agent:</span> {{ t.agentName }}</span> }
        </div>
      </div>

      <!-- Lifecycle controls -->
      @if (canAdvance() && t.allowedNextStages.length) {
        <div class="card">
          <strong>Advance stage</strong>
          <div class="row" style="margin-top: 0.6rem;">
            @for (s of t.allowedNextStages; track s) {
              <button class="btn small" [disabled]="busy()" (click)="advance(t.id, s)">→ {{ s }}</button>
            }
          </div>
        </div>
      }

      <!-- Stage history -->
      <div class="card">
        <strong>Lifecycle history</strong>
        @if (t.history.length) {
          <table style="margin-top: 0.6rem;">
            <thead><tr><th>Transition</th><th>By</th><th>Comment</th><th>When</th></tr></thead>
            <tbody>
              @for (h of t.history; track $index) {
                <tr>
                  <td>{{ h.fromStage }} → {{ h.toStage }}</td>
                  <td>{{ h.changedBy }}</td>
                  <td class="muted">{{ h.comment || '—' }}</td>
                  <td class="muted">{{ h.changedAt | date:'short' }}</td>
                </tr>
              }
            </tbody>
          </table>
        } @else {
          <p class="muted" style="margin-bottom: 0;">No transitions recorded yet.</p>
        }
      </div>

      <!-- AI summary -->
      <div class="card">
        <div class="row">
          <strong>🤖 AI summary</strong>
          <span class="spacer"></span>
          <button class="btn small secondary" [disabled]="busy()" (click)="summarize(t.id)">
            {{ busy() ? 'Generating…' : 'Generate' }}
          </button>
        </div>
        <p class="muted" style="margin: 0.6rem 0 0; font-size: 0.85rem;">
          Generates a narrative summary and key insights in a popup.
        </p>
      </div>
    } @else if (!error()) {
      <p class="muted">Loading…</p>
    }

    <!-- AI summary popup -->
    @if (showSummary() && summary(); as s) {
      <app-modal title="🤖 AI Transaction Summary" (close)="showSummary.set(false)">
        <p style="margin: 0 0 0.8rem;">{{ s.summary }}</p>
        <strong style="font-size: 0.85rem;">Key insights</strong>
        <ul style="margin: 0.4rem 0;">
          @for (i of s.keyInsights; track $index) { <li>{{ i }}</li> }
        </ul>
        <span class="muted" style="font-size: 0.75rem;">Provider: {{ s.provider }}</span>
      </app-modal>
    }
  `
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
