import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { TransactionSummary } from '../core/models';

@Component({
  selector: 'app-summary-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule],
  templateUrl: './summary-dialog.component.html'
})
export class SummaryDialogComponent {
  constructor(@Inject(MAT_DIALOG_DATA) public summary: TransactionSummary) {}
}
