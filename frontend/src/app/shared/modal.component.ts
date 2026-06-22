import { Component, EventEmitter, Input, Output, signal } from '@angular/core';

@Component({
  selector: 'app-modal',
  standalone: true,
  template: `
    <div class="modal-backdrop" [class.closing]="closing()" (click)="requestClose()">
      <div class="modal" [class.closing]="closing()" (click)="$event.stopPropagation()">
        <button class="modal-close" type="button" (click)="requestClose()">✕</button>
        @if (title) { <h3 style="margin: 0 0 0.8rem;">{{ title }}</h3> }
        <ng-content />
      </div>
    </div>
  `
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
