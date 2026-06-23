import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../core/auth.service';
import { ToastService } from '../../core/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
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
