import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild, ViewEncapsulation, inject } from '@angular/core';
import { SelectionModel } from '@angular/cdk/collections';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Customer, CustomerListFilter } from '../customer.types';
import { CustomerService } from '../customer.service';
import { LookupService } from '../lookup.service';
import { debounceTime, Subject, takeUntil, map } from 'rxjs';
import { FuseConfirmationService } from '@fuse/services/confirmation';
import { UserService } from 'app/core/user/user.service';
import { User } from 'app/core/user/user.types';
import { RouterLink } from '@angular/router';
import { UserAvatarComponent } from 'app/shared/components/user-avatar/user-avatar.component';

@Component({
    selector     : 'customers-list',
    templateUrl  : './list.component.html',
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    standalone   : true,
    imports      : [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        MatButtonModule,
        MatCheckboxModule,
        MatFormFieldModule,
        MatIconModule,
        MatInputModule,
        MatMenuModule,
        MatPaginatorModule,
        MatSelectModule,
        MatTableModule,
        MatSnackBarModule,
        MatTooltipModule,
        MatProgressBarModule,
        RouterLink,
        UserAvatarComponent
    ]
})
export class ListComponent implements OnInit, OnDestroy {
    @ViewChild(MatPaginator) private _paginator: MatPaginator;

    private _customerService = inject(CustomerService);
    private _lookupService = inject(LookupService);
    private _userService = inject(UserService);
    private _fuseConfirmationService = inject(FuseConfirmationService);
    private _snackBar = inject(MatSnackBar);

    customers: Customer[] = [];
    dataSource: MatTableDataSource<Customer> = new MatTableDataSource();
    selection = new SelectionModel<Customer>(true, []);
    displayedColumns: string[] = ['select', 'code', 'name', 'type', 'email', 'status', 'action'];
    
    filters: CustomerListFilter = {
        currentPage: 1,
        pageSize: 10,
        searchString: '',
        includeInactive: false,
        varifiedType: 'all',
        contactType: 0,
        includeArchived: false,
        includeExcluded: false
    };
    
    contactTypes: any[] = [];
    customerTypes: any[] = [];
    staff: any[] = [];
    isLoading: boolean = false;
    isChecker: boolean = false;
    isAdmin: boolean = false;
    isSuperAdmin: boolean = false;
    stats: any = {
        total: 0,
        verified: 0,
        unverified: 0,
        active: 0,
        inactive: 0
    };
    
    totalCount: number = 0;
    searchInputControl: FormControl = new FormControl();
    private _changeDetectorRef = inject(ChangeDetectorRef);
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor() {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    ngOnInit(): void {
        this.loadLookups();
        this.loadStatistics();
        this.loadCustomers();
        
        // Check if user is a checker
        this._userService.user$
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe((user: User) => {
                this.isChecker = user.isChecker || user.isAdmin || user.isSuperAdmin;
                this.isAdmin = user.isAdmin || user.isSuperAdmin;
                this.isSuperAdmin = user.isSuperAdmin;
                this._changeDetectorRef.markForCheck();
            });

        // Setup search throttling
        this.searchInputControl.valueChanges.pipe(
            debounceTime(400),
            takeUntil(this._unsubscribeAll)
        ).subscribe(searchString => {
            this.filters.searchString = searchString;
            this.filters.currentPage = 1;
            this.loadCustomers();
        });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    loadLookups(): void {
        this._lookupService.getLookups()
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe(lookups => {
                this.contactTypes = lookups.contactTypes;
                this.customerTypes = lookups.customerTypes;
                this.staff = lookups.staff;
                this._changeDetectorRef.markForCheck();
            });
    }

    loadCustomers(): void {
        this.isLoading = true;
        this._changeDetectorRef.markForCheck();
        
        this._customerService.getCustomers(this.filters)
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe({
                next: (response) => {
                    this.customers = response.items;
                    this.totalCount = response.totalCount;
                    this.dataSource.data = response.items;
                    this.isLoading = false;
                    this._changeDetectorRef.markForCheck();
                },
                error: () => {
                    this.isLoading = false;
                    this._changeDetectorRef.markForCheck();
                }
            });
    }

    loadStatistics(): void {
        this._customerService.getStatistics()
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe(stats => {
                this.stats = stats;
                this._changeDetectorRef.markForCheck();
            });
    }

    onPageChange(event: any): void {
        this.filters.currentPage = event.pageIndex + 1;
        this.filters.pageSize = event.pageSize;
        this.loadCustomers();
    }

    onFilterChange(): void {
        this.filters.currentPage = 1;
        this.loadCustomers();
    }



    getCustomerTypeLabel(typeId: number): string {
        if (!this.customerTypes?.length) return '';
        const type = this.customerTypes.find(t => t.id === typeId);
        return type ? type.customerTypeNM : 'Other';
    }

    deleteCustomer(id: number): void {
        const dialogRef = this._fuseConfirmationService.open({
            title  : 'Delete Contact',
            message: 'Are you sure you want to delete this contact? This action cannot be undone.',
            icon   : {
                show: true,
                name: 'heroicons_outline:exclamation-triangle',
                color: 'warn',
            },
            actions: {
                confirm: {
                    show : true,
                    label: 'Delete',
                    color: 'warn',
                },
                cancel : {
                    show : true,
                    label: 'Cancel',
                },
            },
            dismissible: true,
        });

        dialogRef.afterClosed().subscribe((result) => {
            if (result === 'confirmed') {
                this.isLoading = true;
                this._customerService.deleteCustomer(id).subscribe({
                    next: () => {
                        this._snackBar.open('Contact deleted successfully.', 'Close', {
                            duration          : 3000,
                            horizontalPosition: 'right',
                            verticalPosition  : 'top',
                            panelClass        : ['bg-green-600', 'text-white']
                        });
                        this.loadCustomers();
                    },
                    error: (err) => {
                        this.isLoading = false;
                        let errorMessage = 'Failed to delete contact.';
                        
                        if (err.status === 403) {
                            errorMessage = 'Access Denied: Only Administrators can delete contacts.';
                        }
                        
                        this._snackBar.open(errorMessage, 'Close', {
                            duration          : 4000,
                            horizontalPosition: 'right',
                            verticalPosition  : 'top',
                            panelClass        : ['bg-red-600', 'text-white']
                        });
                    }
                });
            }
        });
    }

    verifyCustomer(customer: Customer): void {
        const dialogRef = this._fuseConfirmationService.open({
            title  : 'Verify Customer',
            message: `Are you sure you want to verify <b>${customer.name}</b>?`,
            icon   : {
                show: true,
                name: 'heroicons_outline:check-badge',
                color: 'success',
            },
            actions: {
                confirm: {
                    show : true,
                    label: 'Verify',
                    color: 'primary',
                },
                cancel : {
                    show : true,
                    label: 'Cancel',
                },
            },
            dismissible: true,
        });

        dialogRef.afterClosed().subscribe((result) => {
            if (result === 'confirmed') {
                this._customerService.verifyCustomer(customer.id).subscribe({
                    next: () => {
                        this._snackBar.open('Customer verified successfully.', 'Close', {
                            duration          : 3000,
                            horizontalPosition: 'right',
                            verticalPosition  : 'top',
                            panelClass        : ['bg-green-600', 'text-white']
                        });
                        this.loadCustomers();
                    },
                    error: (err) => {
                        console.error('Verification error:', err);
                        const message = err.error?.message || (typeof err.error === 'string' ? err.error : 'Failed to verify customer.');
                        this._snackBar.open(message, 'Close', {
                            duration          : 7000,
                            horizontalPosition: 'right',
                            verticalPosition  : 'top',
                            panelClass        : ['bg-red-600', 'text-white']
                        });
                    }
                });
            }
        });
    }

    /**
     * Whether the number of selected elements matches the total number of rows.
     */
    isAllSelected(): boolean {
        const numSelected = this.selection.selected.length;
        const numRows = this.dataSource.data.length;
        return numSelected === numRows;
    }

    /**
     * Selects all rows if they are not all selected; otherwise clear selection.
     */
    masterToggle(): void {
        this.isAllSelected() ?
            this.selection.clear() :
            this.dataSource.data.forEach(row => this.selection.select(row));
    }

    /**
     * Bulk Activate/Deactivate
     */
    bulkToggleStatus(isActive: boolean): void {
        const customerIds = this.selection.selected.map(c => c.id);
        const action = isActive ? 'activate' : 'deactivate';
        
        const confirmation = this._fuseConfirmationService.open({
            title  : `${isActive ? 'Activate' : 'Deactivate'} Customers`,
            message: `Are you sure you want to ${action} ${customerIds.length} selected customers?`,
            actions: {
                confirm: {
                    label: isActive ? 'Activate' : 'Deactivate',
                    color: isActive ? 'primary' : 'warn'
                }
            }
        });

        confirmation.afterClosed().subscribe((result) => {
            if ( result === 'confirmed' ) {
                this._customerService.bulkUpdateStatus(customerIds, isActive).subscribe(() => {
                    this._snackBar.open(`Successfully updated ${customerIds.length} customers`, 'OK', { duration: 3000 });
                    this.selection.clear();
                    this.loadCustomers();
                });
            }
        });
    }

    /**
     * Bulk Archive
     */
    bulkArchive(): void {
        const customerIds = this.selection.selected.map(c => c.id);
        
        const confirmation = this._fuseConfirmationService.open({
            title  : 'Archive Customers',
            message: `Are you sure you want to archive ${customerIds.length} selected customers? This will hide them from the main list.`,
            actions: {
                confirm: {
                    label: 'Archive',
                    color: 'warn'
                }
            }
        });

        confirmation.afterClosed().subscribe((result) => {
            if ( result === 'confirmed' ) {
                this._customerService.bulkArchive(customerIds).subscribe(() => {
                    this._snackBar.open(`Successfully archived ${customerIds.length} customers`, 'OK', { duration: 3000 });
                    this.selection.clear();
                    this.loadCustomers();
                });
            }
        });
    }

    /**
     * Bulk Assign Partner/Staff In Charge
     */
    bulkAssign(type: 'partner' | 'staffInCharge', staffId: number): void {
        const customerIds = this.selection.selected.map(c => c.id);
        const partnerId = type === 'partner' ? staffId : undefined;
        const staffInChargeId = type === 'staffInCharge' ? staffId : undefined;

        this._customerService.bulkAssignStaff(customerIds, partnerId, staffInChargeId).subscribe(() => {
            this._snackBar.open(`Successfully reassigned ${customerIds.length} customers`, 'OK', { duration: 3000 });
            this.selection.clear();
            this.loadCustomers();
        });
    }

    /**
     * Bulk Verify
     */
    bulkVerify(): void {
        const customerIds = this.selection.selected.map(c => c.id);
        
        const confirmation = this._fuseConfirmationService.open({
            title  : 'Verify Customers',
            message: `Are you sure you want to verify ${customerIds.length} selected customers?`,
            actions: {
                confirm: {
                    label: 'Verify',
                    color: 'primary'
                }
            }
        });

        confirmation.afterClosed().subscribe((result) => {
            if ( result === 'confirmed' ) {
                this._customerService.bulkVerify(customerIds).subscribe(() => {
                    this._snackBar.open(`Successfully verified ${customerIds.length} customers`, 'OK', { duration: 3000 });
                    this.selection.clear();
                    this.loadCustomers();
                });
            }
        });
    }

    /**
     * Helper to check if any selected items are archived
     */
    get hasArchivedInSelection(): boolean {
        return this.selection.selected.some(c => c.isArchived);
    }

    /**
     * Export data to Excel
     */
    exportData(selectedOnly: boolean = false): void {
        const customerIds = selectedOnly ? this.selection.selected.map(c => c.id) : null;
        
        const obs = selectedOnly && customerIds ? 
            this._customerService.exportSelected(customerIds) : 
            this._customerService.exportAll();

        obs.subscribe((blob) => {
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = selectedOnly ? 'SelectedCustomers.xlsx' : 'Customers.xlsx';
            link.click();
            window.URL.revokeObjectURL(url);
        });
    }
}
