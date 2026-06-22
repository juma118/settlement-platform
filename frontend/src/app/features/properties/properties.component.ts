import { Component, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { ToastService } from '../../core/toast.service';
import { Property } from '../../core/models';

@Component({
  selector: 'app-properties',
  standalone: true,
  imports: [CurrencyPipe, FormsModule],
  template: `
    <div class="row" style="margin-bottom: 1rem;">
      <h2 style="margin: 0;">Properties</h2>
      <span class="spacer"></span>
      <input style="max-width: 220px;" [(ngModel)]="city" (keyup.enter)="load()" placeholder="Filter by city…" />
      <button class="btn small secondary" (click)="load()">Filter</button>
    </div>

    @if (loading()) { <p class="muted">Loading…</p> }
    @if (error()) { <p class="error">{{ error() }}</p> }

    <div class="grid fx-stagger">
      @for (p of properties(); track p.id) {
        <div class="card">
          <div class="row">
            <strong>{{ p.title }}</strong>
            <span class="spacer"></span>
            <span class="badge {{ p.status.toLowerCase() }}">{{ p.status }}</span>
          </div>
          <p class="muted" style="margin: 0.4rem 0;">{{ p.address }}, {{ p.city }}</p>
          @if (p.description) { <p style="font-size: 0.88rem;">{{ p.description }}</p> }
          <div class="row" style="margin-top: 0.6rem;">
            <strong>{{ p.price | currency:'USD':'symbol':'1.0-0' }}</strong>
            <span class="spacer"></span>
            <span class="muted" style="font-size: 0.8rem;">Listed by {{ p.ownerName }}</span>
          </div>
          @if (canBuy() && p.status === 'Available') {
            <button class="btn small" style="margin-top: 0.8rem;" (click)="startTransaction(p)">
              Start transaction
            </button>
          }
        </div>
      } @empty {
        <p class="muted">No properties found.</p>
      }
    </div>
  `
})
export class PropertiesComponent implements OnInit {
  properties = signal<Property[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  city = '';

  constructor(
    private api: ApiService,
    public auth: AuthService,
    private router: Router,
    private toast: ToastService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  canBuy(): boolean {
    return this.auth.hasRole('Buyer', 'Admin', 'Agent');
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.api.getProperties(this.city.trim() || undefined).subscribe({
      next: (p) => {
        this.properties.set(p);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.detail ?? 'Failed to load properties.');
        this.loading.set(false);
      }
    });
  }

  startTransaction(p: Property): void {
    const buyerId = this.auth.user()?.id;
    if (!buyerId) {
      this.router.navigate(['/login']);
      return;
    }
    this.api.createTransaction({ propertyId: p.id, buyerId, amount: 0 }).subscribe({
      next: (tx) => {
        this.toast.success(`Transaction ${tx.referenceCode} started`);
        this.router.navigate(['/transactions', tx.id]);
      },
      error: (err) => {
        const detail = err?.error?.detail ?? 'Could not start transaction.';
        this.error.set(detail);
        this.toast.error(detail);
      }
    });
  }
}
