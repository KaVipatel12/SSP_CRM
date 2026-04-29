import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';

@Component({
    selector: 'temporary-assignment-dialog',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        MatButtonModule,
        MatDialogModule,
        MatFormFieldModule,
        MatInputModule,
        MatSelectModule,
        MatDatepickerModule,
        MatNativeDateModule,
        MatIconModule
    ],
    templateUrl: './temporary-assignment-dialog.component.html'
})
export class TemporaryAssignmentDialogComponent {
    form: FormGroup;
    staffList: any[] = [];
    jobCount: number = 0;
    minDate: Date = new Date(); // Can only assign to future dates

    constructor(
        private _formBuilder: FormBuilder,
        public dialogRef: MatDialogRef<TemporaryAssignmentDialogComponent>,
        @Inject(MAT_DIALOG_DATA) public data: { staffList: any[], jobCount: number, job?: any }
    ) {
        this.staffList = data.staffList || [];
        this.jobCount = data.jobCount;
        
        // Default values
        let staffId = '';
        let untilDate = new Date();
        untilDate.setDate(untilDate.getDate() + 1);
        let note = '';

        // Pre-fill if editing a single job that's already temporarily assigned
        if (data.job && data.job.originalResponsibleId) {
            staffId = data.job.responsibleId;
            untilDate = new Date(data.job.temporaryAssignmentUntil);
            note = data.job.temporaryAssignmentNote || '';
        }

        this.form = this._formBuilder.group({
            staffId: [staffId, Validators.required],
            untilDate: [untilDate, Validators.required],
            note: [note, Validators.required]
        });
    }

    getSelectedStaffName(id: any): string {
        const staff = this.staffList.find(s => s.id === id);
        return staff ? `${staff.firstName} ${staff.lastName}` : '';
    }

    revert(): void {
        this.dialogRef.close({ revert: true });
    }

    submit(): void {
        console.log('[TempAssign] Submitting Form:', this.form.value);
        if (this.form.invalid) {
            console.warn('[TempAssign] Form is INVALID:', this.form.errors);
            return;
        }
        this.dialogRef.close(this.form.value);
    }
}
