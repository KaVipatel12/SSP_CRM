import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'user-avatar',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div [ngStyle]="avatarStyle"
         [class]="'flex items-center justify-center font-bold uppercase shadow-sm ' + customClass"
         [ngClass]="{
            'ring-2 ring-card': size > 30,
            'ring-1 ring-card': size <= 30 && size > 24,
            'bg-primary/10 text-primary': usePrimaryMode && !backgroundColor,
            'bg-gray-100 text-gray-600': !usePrimaryMode && !backgroundColor && !useRandomColor
         }">
      {{ initials }}
    </div>
  `,
  styles: [`
    :host {
      display: inline-block;
      vertical-align: middle;
    }
  `]
})
export class UserAvatarComponent implements OnChanges {
  @Input() name: string = '';
  @Input() size: number = 40;
  @Input() customClass: string = 'rounded-full';
  @Input() backgroundColor: string = '';
  @Input() textColor: string = '';
  @Input() usePrimaryMode: boolean = true;
  @Input() useRandomColor: boolean = false;

  initials: string = '';
  avatarStyle: any = {};

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['name'] || changes['size'] || changes['backgroundColor'] || changes['textColor'] || changes['usePrimaryMode'] || changes['useRandomColor']) {
      this.generateAvatar();
    }
  }

  private generateAvatar(): void {
    const isSmall = this.size <= 30;
    this.initials = this.getInitials(this.name, isSmall);
    
    const bgColor = this.backgroundColor || (this.useRandomColor ? this.getColorFromName(this.name) : '');
    const txtColor = this.textColor || (this.useRandomColor ? '#FFFFFF' : '');

    this.avatarStyle = {
      'width': `${this.size}px`,
      'height': `${this.size}px`,
      'min-width': `${this.size}px`,
      'min-height': `${this.size}px`,
      'font-size': isSmall ? `${this.size / 2.2}px` : `${this.size / 2.5}px`,
      'line-height': `${this.size}px`
    };

    if (bgColor) {
        this.avatarStyle['background-color'] = bgColor;
    }
    if (txtColor) {
        this.avatarStyle['color'] = txtColor;
    }
  }

  private getInitials(name: string | undefined, single: boolean = false): string {
    if (!name) return '?';
    const parts = name.trim().split(' ');
    
    if (single) {
        return parts[0][0].toUpperCase();
    }

    if (parts.length === 1) return parts[0].substring(0, 2).toUpperCase();
    return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
  }

  private getColorFromName(name: string): string {
    if (!name) return '#cbd5e1'; // gray-300
    
    let hash = 0;
    for (let i = 0; i < name.length; i++) {
      hash = name.charCodeAt(i) + ((hash << 5) - hash);
    }

    const colors = [
      '#6366f1', // Indigo
      '#8b5cf6', // Violet
      '#d946ef', // Fuchsia
      '#f43f5e', // Rose
      '#ef4444', // Red
      '#f97316', // Orange
      '#f59e0b', // Amber
      '#10b981', // Emerald
      '#06b6d4', // Cyan
      '#0ea5e9', // Sky
      '#3b82f6'  // Blue
    ];

    const index = Math.abs(hash) % colors.length;
    return colors[index];
  }
}
