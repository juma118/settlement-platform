import { Component, OnInit, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Transaction } from '../../core/models';

@Component({
  selector: 'app-transactions',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  template: `
    <h2>Transactions</h2>

    @if (loading()) { <p class="muted">Loading…</p> }
    @if (error()) { <p class="error">{{ error() }}</p> }

    <div class="card" style="padding: 0;">
      <table>
        <thead>
          <tr>
            <th>Reference</th><th>Property</th><th>Buyer</th><th>Amount</th><th>Stage</th><th>Created</th><th></th>
          </tr>
        </thead>
        <tbody class="fx-stagger">
          @for (t of transactions(); track t.id) {
            <tr>
              <td><code>{{ t.referenceCode }}</code></td>
              <td>{{ t.propertyTitle }}</td>
              <td>{{ t.buyerName }}</td>
              <td>{{ t.amount | currency:'USD':'symbol':'1.0-0' }}</td>
              <td><span class="badge {{ t.stage.toLowerCase() }}">{{ t.stage }}</span></td>
              <td class="muted">{{ t.createdAt | date:'mediumDate' }}</td>
              <td><a [routerLink]="['/transactions', t.id]" class="btn small secondary">View</a></td>
            </tr>
          } @empty {
            <tr><td colspan="7" class="muted" style="padding: 1rem;">No transactions yet.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class TransactionsComponent implements OnInit {
  transactions = signal<Transaction[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loading.set(true);
    this.api.getTransactions().subscribe({
      next: (t) => {
        this.transactions.set(t);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.detail ?? 'Failed to load transactions.');
        this.loading.set(false);
      }
    });
  }
}
