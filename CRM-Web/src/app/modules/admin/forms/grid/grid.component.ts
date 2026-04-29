import { ChangeDetectionStrategy, Component, inject, Input, OnInit, ViewEncapsulation } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, UntypedFormControl } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { fuseAnimations } from '@fuse/animations';
import { FormMaster, FormsService } from 'app/modules/admin/forms/forms.service';
import { FormContactPickerComponent } from 'app/modules/admin/forms/contact-picker/contact-picker.component';
import { BehaviorSubject, combineLatest, map, Observable, startWith } from 'rxjs';
import { Router } from '@angular/router';

@Component({
    selector       : 'forms-grid',
    templateUrl    : './grid.component.html',
    encapsulation  : ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations     : fuseAnimations,
    standalone     : true,
    imports        : [CommonModule, FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatIconModule, MatButtonModule, MatSelectModule, MatTooltipModule, MatDialogModule]
})
export class FormsGridComponent implements OnInit
{
    private _formsService = inject(FormsService);
    private _matDialog = inject(MatDialog);
    private _router = inject(Router);

    @Input() customerId: number | null = null;
    @Input() showFilters: boolean = true;

    forms$: Observable<FormMaster[]>;
    categories$: Observable<string[]>;
    searchInputControl: UntypedFormControl = new UntypedFormControl('');
    filterCategory$: BehaviorSubject<string> = new BehaviorSubject('all');

    /**
     * On init
     */
    ngOnInit(): void
    {
        // Get the forms
        this._formsService.getForms(this.customerId).subscribe();

        // Setup filter logic
        this.forms$ = combineLatest([
            this._formsService.forms$,
            this.searchInputControl.valueChanges.pipe(startWith('')),
            this.filterCategory$
        ]).pipe(
            map(([forms, query, category]) => {
                if (!forms) return [];

                return forms.filter(form => {
                    const matchesQuery = form.name.toLowerCase().includes(query.toLowerCase());
                    const matchesCategory = category === 'all' || form.category === category;
                    return matchesQuery && matchesCategory;
                });
            })
        );

        // Get unique categories for the filter
        this.categories$ = this._formsService.forms$.pipe(
            map(forms => {
                if (!forms) return [];
                const categories = forms.map(f => f.category).filter((c): c is string => !!c);
                return Array.from(new Set(categories));
            })
        );
    }

    /**
     * Handle form action
     */
    onAction(form: FormMaster, action: string): void
    {
        // If customerId is provided, go straight to the action
        if (this.customerId)
        {
            const queryParams: any = { 
                customerId: this.customerId,
                from: 'customer' // <--- Tell the view we came from the customer page
            };
            if (action === 'email') queryParams.action = 'email';
            
            this._router.navigate(['/forms/view', form.slug], { queryParams });
        }
        else
        {
            // Otherwise open picker
            this.openContactPicker(form);
        }
    }

    /**
     * Open contact picker dialog
     */
    openContactPicker(form: FormMaster): void
    {
        this._matDialog.open(FormContactPickerComponent, {
            autoFocus: false,
            width: '520px',
            panelClass: 'contact-picker-dialog'
        }).afterClosed().subscribe((result) => {
            if (!result) return;

            const queryParams: any = {
                from: 'dashboard' // <--- Tell the view we came from the dashboard
            };
            if (result.contact) {
                queryParams.customerId = result.contact.id;
            }

            // Navigate to form preview/generation page
            this._router.navigate(['/forms/view', form.slug], { queryParams });
        });
    }

    /**
     * Filter by category
     */
    filterByCategory(category: string): void
    {
        this.filterCategory$.next(category);
    }

    /**
     * Get mapped icon to fix legacy heroicons names
     */
    getIcon(icon: string): string
    {
        if (!icon) return 'heroicons_outline:document-text';

        // Comprehensive Legacy to V2 mapping
        const mapping: { [key: string]: string } = {
            'speakerphone': 'megaphone',
            'user-add': 'user-plus',
            'user-remove': 'user-minus',
            'refresh': 'arrow-path',
            'cash': 'banknotes',
            'search': 'magnifying-glass',
            'clipboard-list': 'clipboard-document-list',
            'clipboard-check': 'clipboard-document-check',
            'mail': 'envelope',
            'mail-open': 'envelope-open',
            'pencil': 'pencil-square',
            'pencil-alt': 'pencil',
            'external-link': 'arrow-top-right-on-square',
            'adjustments': 'adjustments-horizontal',
            'ban': 'no-symbol',
            'chat': 'chat-bubble-left-right',
            'check-badge': 'badge-check',
            'collection': 'squares-2x2',
            'color-swatch': 'swatch',
            'cursor-click': 'cursor-arrow-rays',
            'desktop-computer': 'computer-desktop',
            'document-add': 'document-plus',
            'document-download': 'document-arrow-down',
            'document-remove': 'document-minus',
            'document-report': 'document-chart-bar',
            'document-search': 'magnifying-glass-circle',
            'dots-circle-horizontal': 'ellipsis-horizontal-circle',
            'dots-horizontal': 'ellipsis-horizontal',
            'dots-vertical': 'ellipsis-vertical',
            'download': 'arrow-down-tray',
            'duplicate': 'squares-plus',
            'emoji-happy': 'face-smile',
            'emoji-sad': 'face-frown',
            'exclamation': 'exclamation-triangle',
            'eye-off': 'eye-slash',
            'fast-forward': 'forward',
            'filter': 'funnel',
            'hand': 'hand-raised',
            'inbox-in': 'inbox-arrow-down',
            'library': 'building-library',
            'lightning-bolt': 'bolt',
            'location-marker': 'map-pin',
            'login': 'arrow-right-on-rectangle',
            'logout': 'arrow-left-on-rectangle',
            'menu': 'bars-3',
            'menu-alt-1': 'bars-3-bottom-left',
            'menu-alt-2': 'bars-3-bottom-right',
            'office-building': 'building-office',
            'photograph': 'photo',
            'plus-sm': 'plus',
            'minus-sm': 'minus',
            'reply': 'arrow-uturn-left',
            'rewind': 'backward',
            'save-as': 'bookmark-square',
            'save': 'bookmark',
            'selector': 'chevron-up-down',
            'status-offline': 'signal-slash',
            'status-online': 'signal',
            'support': 'lifebuoy',
            'switch-horizontal': 'arrows-right-left',
            'switch-vertical': 'arrows-up-down',
            'table': 'table-cells',
            'template': 'rectangle-group',
            'terminal': 'command-line',
            'thumb-down': 'hand-thumb-down',
            'thumb-up': 'hand-thumb-up',
            'translate': 'language',
            'upload': 'arrow-up-tray',
            'view-boards': 'view-columns',
            'view-grid': 'squares-2x2',
            'view-list': 'bars-3-bottom-left',
            'volume-off': 'speaker-x-mark',
            'volume-up': 'speaker-wave',
            'x': 'x-mark'
        };

        const parts = icon.split(':');
        if (parts.length === 2)
        {
            const iconName = parts[1];
            if (mapping[iconName])
            {
                return `${parts[0]}:${mapping[iconName]}`;
            }
        }

        return icon;
    }

    /**
     * Track by function for ngFor
     */
    trackByFn(index: number, item: any): any
    {
        return item.id || index;
    }
}
