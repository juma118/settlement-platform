import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { ToastService } from '../../core/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="card" style="max-width: 420px; margin: 2rem auto;">
      <h2 style="margin-top: 0;">{{ mode() === 'login' ? 'Sign in' : 'Create account' }}</h2>

      @if (mode() === 'register') {
        <label>Full name</label>
        <input [(ngModel)]="fullName" placeholder="Jane Doe" />
        <label>Role</label>
        <select [(ngModel)]="role">
          <option value="Buyer">Buyer</option>
          <option value="Seller">Seller</option>
          <option value="Agent">Agent</option>
        </select>
      }

      <label>Email</label>
      <input [(ngModel)]="email" type="email" placeholder="buyer@settlement.local" />
      <label>Password</label>
      <input [(ngModel)]="password" type="password" placeholder="Password123!" />

      @if (error()) { <p class="error">{{ error() }}</p> }

      <div class="row" style="margin-top: 1rem;">
        <button class="btn" [disabled]="loading()" (click)="submit()">
          {{ loading() ? 'Please wait…' : (mode() === 'login' ? 'Sign in' : 'Register') }}
        </button>
        <span class="spacer"></span>
        <a href="javascript:void(0)" (click)="toggle()">
          {{ mode() === 'login' ? 'Need an account?' : 'Have an account?' }}
        </a>
      </div>

      @if (mode() === 'login') {
        <p class="muted" style="margin-top: 1rem; font-size: 0.8rem;">
          Demo accounts (password <code>Password123!</code>):<br />
          admin&#64;settlement.local · agent&#64;settlement.local · seller&#64;settlement.local · buyer&#64;settlement.local
        </p>
      }
    </div>
  `
})
export class LoginComponent {
  mode = signal<'login' | 'register'>('login');
  loading = signal(false);
  error = signal<string | null>(null);

  email = '';
  password = '';
  fullName = '';
  role = 'Buyer';

  constructor(private auth: AuthService, private router: Router, private toast: ToastService) {}

  toggle(): void {
    this.mode.set(this.mode() === 'login' ? 'register' : 'login');
    this.error.set(null);
  }

  submit(): void {
    this.loading.set(true);
    this.error.set(null);

    const obs =
      this.mode() === 'login'
        ? this.auth.login(this.email, this.password)
        : this.auth.register(this.email, this.fullName, this.password, this.role);

    obs.subscribe({
      next: (res) => {
        this.toast.success(`Welcome, ${res.user.fullName}`);
        this.router.navigate(['/transactions']);
      },
      error: (err) => {
        const detail = err?.error?.detail ?? 'Authentication failed.';
        this.error.set(detail);
        this.toast.error(detail);
        this.loading.set(false);
      }
    });
  }
}
