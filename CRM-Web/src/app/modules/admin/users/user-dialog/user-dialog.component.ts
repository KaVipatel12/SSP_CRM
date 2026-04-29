import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { User, AdminUserService } from '../users.service';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'user-dialog',
    templateUrl: './user-dialog.component.html',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatButtonModule,
        MatIconModule,
        MatFormFieldModule,
        MatInputModule,
        MatCheckboxModule,
        MatProgressSpinnerModule,
        MatSnackBarModule
    ]
})
export class UserDialogComponent implements OnInit {
    userForm: FormGroup;
    isEdit: boolean = false;
    isSaving: boolean = false;
    showPassword: boolean = false;
    availableRoles: string[] = ['Admin', 'Checker'];

    constructor(
        private _formBuilder: FormBuilder,
        private _dialogRef: MatDialogRef<UserDialogComponent>,
        private _adminUserService: AdminUserService,
        private _snackBar: MatSnackBar,
        @Inject(MAT_DIALOG_DATA) public data: any
    ) {
        this.isEdit = !!(data && data.user);
    }

    ngOnInit(): void {
        this.userForm = this._formBuilder.group({
            id: [this.data?.user?.id || (this.data?.user as any)?.Id || 0],
            firstName: [this.data?.user?.firstName || (this.data?.user as any)?.FirstName || '', Validators.required],
            lastName: [this.data?.user?.lastName || (this.data?.user as any)?.LastName || '', Validators.required],
            email: [this.data?.user?.email || (this.data?.user as any)?.Email || '', [Validators.required, Validators.email]],
            password: ['', this.isEdit ? [] : [Validators.required, Validators.minLength(6)]],
            roles: [this.data?.user?.roles || (this.data?.user as any)?.Roles || ['Staff'], Validators.required],
            isActive: [this.data?.user?.isActive ?? (this.data?.user as any)?.IsActive ?? true]
        });
    }

    addRole(role: string): void {
        const roles = [...this.userForm.get('roles').value];
        if (!roles.includes(role)) {
            roles.push(role);
            this.userForm.get('roles').setValue(roles);
        }
    }

    removeRole(role: string): void {
        const roles = this.userForm.get('roles').value.filter(r => r !== role);
        this.userForm.get('roles').setValue(roles);
    }

    toggleActive(): void {
        this.userForm.get('isActive').setValue(!this.userForm.get('isActive').value);
    }

    save(): void {
        if (this.userForm.invalid) return;

        this.isSaving = true;
        const formData = this.userForm.value;

        if (this.isEdit) {
            this._adminUserService.updateUser(formData).subscribe({
                next: () => {
                    this._snackBar.open('Staff member updated successfully', 'OK', { duration: 3000 });
                    this._dialogRef.close(true);
                },
                error: (err) => {
                    const message = err.error?.message || 'Update failed. Please try again.';
                    this._snackBar.open(message, 'ERROR', { duration: 5000 });
                    this.isSaving = false;
                }
            });
        } else {
            this._adminUserService.createUser(formData).subscribe({
                next: () => {
                    this._snackBar.open('Staff member created successfully', 'OK', { duration: 3000 });
                    this._dialogRef.close(true);
                },
                error: (err) => {
                    const message = err.error?.message || 'Creation failed. Please try again.';
                    this._snackBar.open(message, 'ERROR', { duration: 5000 });
                    this.isSaving = false;
                }
            });
        }
    }

    close(): void {
        this._dialogRef.close();
    }
}
