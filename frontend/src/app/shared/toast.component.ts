import { Component } from '@angular/core';
import { ToastService, ToastType } from '../core/toast.service';

@Component({
  selector: 'app-toast',
  standalone: true,
  templateUrl: './toast.component.html'
})
export class ToastComponent {
  constructor(public toasts: ToastService) {}

  icon(type: ToastType): string {
    return type === 'success' ? '✓' : type === 'error' ? '✕' : 'i';
  }
}
