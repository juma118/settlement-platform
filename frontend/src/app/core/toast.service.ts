import { Injectable, signal } from '@angular/core';

export type ToastType = 'success' | 'error' | 'info';

export interface Toast {
  id: number;
  message: string;
  type: ToastType;
  leaving: boolean;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private counter = 0;
  readonly toasts = signal<Toast[]>([]);

  success(message: string): void { this.show(message, 'success'); }
  error(message: string): void { this.show(message, 'error', 5000); }
  info(message: string): void { this.show(message, 'info'); }

  show(message: string, type: ToastType = 'info', duration = 3500): void {
    const id = ++this.counter;
    this.toasts.update((list) => [...list, { id, message, type, leaving: false }]);
    setTimeout(() => this.dismiss(id), duration);
  }

  dismiss(id: number): void {
    // Flag as leaving so the exit animation plays, then remove from the DOM.
    this.toasts.update((list) => list.map((t) => (t.id === id ? { ...t, leaving: true } : t)));
    setTimeout(() => {
      this.toasts.update((list) => list.filter((t) => t.id !== id));
    }, 250);
  }
}
