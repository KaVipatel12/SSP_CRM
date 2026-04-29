import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild, ViewEncapsulation, inject } from '@angular/core';
import { FuseConfirmationService } from '@fuse/services/confirmation';
import { SelectionModel } from '@angular/cdk/collections';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { RouterModule } from '@angular/router';
import { FuseAlertComponent } from '@fuse/components/alert';
import { AdminUserService, User, Role } from './users.service';
import { UserService } from 'app/core/user/user.service';
import { User as CurrentUser } from 'app/core/user/user.types';
import { Subject, takeUntil, map, switchMap, debounceTime, distinctUntilChanged } from 'rxjs';

import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { UserDialogComponent } from './user-dialog/user-dialog.component';
import { UserAvatarComponent } from 'app/shared/components/user-avatar/user-avatar.component';

@Component({
    selector       : 'admin-users',
    templateUrl    : './users.component.html',
    encapsulation  : ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    standalone     : true,
    imports        : [
        CommonModule, RouterModule, MatButtonModule, MatIconModule, MatTableModule, 
        MatSortModule, MatPaginatorModule, MatProgressBarModule, MatFormFieldModule, 
        MatInputModule, MatSelectModule, MatCheckboxModule, MatTooltipModule, 
        MatMenuModule, FormsModule, ReactiveFormsModule, MatDialogModule,
        MatSnackBarModule, UserAvatarComponent
    ]
})
export class UsersComponent implements OnInit, OnDestroy {
    private _adminUserService = inject(AdminUserService);
    private _changeDetectorRef = inject(ChangeDetectorRef);
    private _matDialog = inject(MatDialog);
    private _userService = inject(UserService);
    private _snackBar = inject(MatSnackBar);
    private _fuseConfirmationService = inject(FuseConfirmationService);

    currentUser: CurrentUser;

    dataSource: MatTableDataSource<User> = new MatTableDataSource();
    displayedColumns: string[] = ['select', 'name', 'email', 'role', 'status', 'action'];
    selection = new SelectionModel<User>(true, []);
    
    @ViewChild(MatPaginator) paginator: MatPaginator;
    @ViewChild(MatSort) sort: MatSort;

    users: User[] = [];
    roles: Role[] = [];
    isLoading: boolean = false;
    
    searchInputControl = new FormControl('');
    roleFilterControl = new FormControl('all');
    statusFilterControl = new FormControl('active');

    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor() {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    ngOnInit(): void {
        // Load data
        this.loadData();

        // Subscribe to users
        this._adminUserService.users$
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe((users) => {
                this.users = users || [];
                this.dataSource.data = this.users;
                this.applyFilters(); // Apply default filters (Active Only)
                this._changeDetectorRef.markForCheck();
            });

        // Subscribe to roles
        this._adminUserService.roles$
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe((roles) => {
                this.roles = roles || [];
                this._changeDetectorRef.markForCheck();
            });

        // Subscribe to current user
        this._userService.user$
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe((user) => {
                this.currentUser = user;
                this._changeDetectorRef.markForCheck();
            });

        // Combined Filter logic
        this.searchInputControl.valueChanges.pipe(takeUntil(this._unsubscribeAll)).subscribe(() => this.applyFilters());
        this.roleFilterControl.valueChanges.pipe(takeUntil(this._unsubscribeAll)).subscribe(() => this.applyFilters());
        this.statusFilterControl.valueChanges.pipe(takeUntil(this._unsubscribeAll)).subscribe(() => this.applyFilters());
            
        // Custom filter predicate for searching across multiple fields
        this.dataSource.filterPredicate = (data: User, filter: string) => {
            const filterObj = JSON.parse(filter);
            
            // Search Text
            const searchStr = (data.firstName + ' ' + data.lastName + ' ' + data.email).toLowerCase();
            const passSearch = !filterObj.search || searchStr.indexOf(filterObj.search.toLowerCase()) !== -1;
            
            // Role Filter
            const passRole = filterObj.role === 'all' || data.roles.includes(filterObj.role);
            
            // Status Filter
            const passStatus = filterObj.status === 'all' || 
                              (filterObj.status === 'active' && data.isActive) || 
                              (filterObj.status === 'inactive' && !data.isActive);
            
            return passSearch && passRole && passStatus;
        };
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    applyFilters(): void {
        const filterValue = {
            search: this.searchInputControl.value,
            role: this.roleFilterControl.value,
            status: this.statusFilterControl.value
        };
        this.dataSource.filter = JSON.stringify(filterValue);
    }

    loadData(): void {
        this.isLoading = true;
        this._adminUserService.getUsers().subscribe(() => {
            this.isLoading = false;
            this._changeDetectorRef.markForCheck();
        });
        this._adminUserService.getRoles().subscribe();
    }

    getAvatarInitials(name: string): string {
        if (!name) return '??';
        const parts = name.split(' ');
        if (parts.length >= 2) {
            return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
        }
        return name.slice(0, 2).toUpperCase();
    }

    canDeactivate(targetUser: User): boolean {
        // If current user is SuperAdmin, they can deactivate anyone
        if (this.currentUser?.isSuperAdmin) return true;

        // If target is Admin or SuperAdmin, a regular Admin cannot deactivate them
        const isTargetAdmin = targetUser.roles.some(r => r === 'Admin' || r === 'SuperAdmin');
        if (isTargetAdmin) return false;

        return true;
    }

    toggleUserStatus(user: User): void {
        const updatedUser = { ...user, isActive: !user.isActive };
        this._adminUserService.updateUser(updatedUser).subscribe(() => {
            this.loadData();
        });
    }

    addUser(): void {
        this._matDialog.open(UserDialogComponent, {
            panelClass: 'mail-compose-dialog',
            width: '720px',
            autoFocus: false
        }).afterClosed().subscribe((result) => {
            if (result) {
                this.loadData();
            }
        });
    }

    editUser(user: User): void {
        this._matDialog.open(UserDialogComponent, {
            panelClass: 'mail-compose-dialog',
            width: '720px',
            autoFocus: false,
            data: { user }
        }).afterClosed().subscribe((result) => {
            if (result) {
                this.loadData();
            }
        });
    }

    deleteUser(id: number): void {
        const confirmation = this._fuseConfirmationService.open({
            title  : 'Deactivate Staff Member',
            message: 'Are you sure you want to deactivate this staff member? They will no longer be able to log in.',
            actions: {
                confirm: {
                    label: 'Deactivate'
                }
            }
        });

        confirmation.afterClosed().subscribe((result) => {
            if ( result === 'confirmed' ) {
                this._adminUserService.deactivateUser(id).subscribe(() => {
                    this.loadData();
                });
            }
        });
    }

    resendInvitation(user: User): void {
        this._adminUserService.resendInvitation(user.id).subscribe({
            next: (response) => {
                this._snackBar.open(response.message || 'Invitation resent successfully', 'Close', {
                    duration: 3000,
                    horizontalPosition: 'right',
                    verticalPosition: 'top'
                });
            },
            error: (err) => {
                this._snackBar.open(err.error?.message || 'Failed to resend invitation', 'Close', {
                    duration: 3000,
                    horizontalPosition: 'right',
                    verticalPosition: 'top',
                    panelClass: ['error-snackbar']
                });
            }
        });
    }

    /**
     * Whether the number of selected elements matches the total number of rows.
     */
    isAllSelected(): boolean {
        const numSelected = this.selection.selected.length;
        const numRows = this.dataSource.filteredData.length;
        return numSelected === numRows;
    }

    /**
     * Selects all rows if they are not all selected; otherwise clear selection.
     */
    masterToggle(): void {
        this.isAllSelected() ?
            this.selection.clear() :
            this.dataSource.filteredData.forEach(row => this.selection.select(row));
    }

    /**
     * Bulk Activate/Deactivate
     */
    bulkToggleStatus(isActive: boolean): void {
        const userIds = this.selection.selected.map(u => u.id);
        const action = isActive ? 'activate' : 'deactivate';
        
        const confirmation = this._fuseConfirmationService.open({
            title  : `${isActive ? 'Activate' : 'Deactivate'} Staff Members`,
            message: `Are you sure you want to ${action} ${userIds.length} selected staff members?`,
            actions: {
                confirm: {
                    label: isActive ? 'Activate' : 'Deactivate'
                }
            }
        });

        confirmation.afterClosed().subscribe((result) => {
            if ( result === 'confirmed' ) {
                this._adminUserService.bulkUpdateStatus(userIds, isActive).subscribe(() => {
                    this._snackBar.open(`Successfully updated ${userIds.length} users`, 'OK', { duration: 3000 });
                    this.selection.clear();
                });
            }
        });
    }

    /**
     * Bulk Resend Invitations
     */
    bulkResend(): void {
        const pendingUsers = this.selection.selected.filter(u => !u.isEmailConfirmed);
        const userIds = pendingUsers.map(u => u.id);

        if (userIds.length === 0) {
            this._snackBar.open('No pending users selected.', 'OK', { duration: 3000 });
            return;
        }

        this._adminUserService.bulkResendInvitations(userIds).subscribe((res) => {
            this._snackBar.open(res.message || `Invitations resent to ${userIds.length} users.`, 'OK', { duration: 3000 });
            this.selection.clear();
        });
    }

    /**
     * Bulk Role Update
     */
    bulkUpdateRoles(roles: string[]): void {
        const userIds = this.selection.selected.map(u => u.id);
        this._adminUserService.bulkUpdateRoles(userIds, roles).subscribe(() => {
            this._snackBar.open('Roles updated successfully.', 'OK', { duration: 3000 });
            this.selection.clear();
        });
    }

    /**
     * Export data to Excel
     */
    exportData(selectedOnly: boolean = false): void {
        const userIds = selectedOnly ? this.selection.selected.map(u => u.id) : null;
        
        const obs = selectedOnly && userIds ? 
            this._adminUserService.exportSelectedUsers(userIds) : 
            this._adminUserService.exportAllUsers();

        obs.subscribe((blob) => {
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = selectedOnly ? 'SelectedStaff.xlsx' : 'StaffList.xlsx';
            link.click();
            window.URL.revokeObjectURL(url);
        });
    }
}
