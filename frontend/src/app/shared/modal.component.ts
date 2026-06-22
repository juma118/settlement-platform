import { Component, EventEmitter, Input, Output, signal } from '@angular/core';

@Component({
  selector: 'app-modal',
  standalone: true,
  templateUrl: './modal.component.html',
  styleUrl: './modal.component.css'
})
export class ModalComponent {
  @Input() title?: string;
  @Output() close = new EventEmitter<void>();

  closing = signal(false);

  requestClose(): void {
    if (this.closing()) return;
    // Play the exit animation before notifying the parent to remove us.
    this.closing.set(true);
    setTimeout(() => this.close.emit(), 200);
  }
}
