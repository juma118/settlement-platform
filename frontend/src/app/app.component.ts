import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth.service';
import { ToastComponent } from './shared/toast.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, ToastComponent],
  template: `
    <header style="background: var(--surface); border-bottom: 1px solid var(--border);">
      <div class="container row" style="padding-top: 0.9rem; padding-bottom: 0.9rem;">
        <strong style="font-size: 1.05rem;">🏢 Settlement Platform</strong>
        <nav class="row" style="gap: 0.75rem; margin-left: 1.5rem;">
          <a routerLink="/properties" routerLinkActive="active">Properties</a>
          @if (auth.isAuthenticated()) {
            <a routerLink="/transactions" routerLinkActive="active">Transactions</a>
          }
        </nav>
        <span class="spacer"></span>
        @if (auth.isAuthenticated()) {
          <span class="muted">{{ auth.user()?.fullName }} · <span class="badge">{{ auth.user()?.role }}</span></span>
          <button class="btn small secondary" (click)="logout()">Logout</button>
        } @else {
          <a routerLink="/login" class="btn small">Sign in</a>
        }
      </div>
    </header>
    <main class="container">
      <router-outlet />
    </main>
    <app-toast />
  `
})
export class AppComponent {
  constructor(public auth: AuthService) {}

  logout(): void {
    this.auth.logout();
  }
}
