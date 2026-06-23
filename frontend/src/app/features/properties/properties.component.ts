import { Component, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { ToastService } from '../../core/toast.service';
import { Property } from '../../core/models';

@Component({
  selector: 'app-properties',
  standalone: true,
  imports: [
    CurrencyPipe,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatChipsModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './properties.component.html',
  styleUrl: './properties.component.css'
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
