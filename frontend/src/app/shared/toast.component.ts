import { Component } from '@angular/core';
import { ToastService, ToastType } from '../core/toast.service';

@Component({
  selector: 'app-toast',
  standalone: true,
  template: `
    <div class="toast-stack">
      @for (t of toasts.toasts(); track t.id) {
        <div class="toast {{ t.type }}" [class.leaving]="t.leaving" (click)="toasts.dismiss(t.id)">
          <span class="toast-icon">{{ icon(t.type) }}</span>
          <span>{{ t.message }}</span>
        </div>
      }
    </div>
  `
})
export class ToastComponent {
  constructor(public toasts: ToastService) {}

  icon(type: ToastType): string {
    return type === 'success' ? '✓' : type === 'error' ? '✕' : 'i';
  }
}
