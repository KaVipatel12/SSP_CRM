import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_BASE_URL } from 'app/app.config';
import { Observable, BehaviorSubject, tap } from 'rxjs';

export interface User {
    id: number;
    email: string;
    firstName: string;
    lastName: string;
    roles: string[];
    isActive: boolean;
    isEmailConfirmed: boolean;
}

export interface Role {
    name: string;
}

@Injectable({
    providedIn: 'root'
})
export class AdminUserService {
    private _httpClient = inject(HttpClient);
    private _baseUrl = inject(API_BASE_URL) + '/api/AdminUsers';

    private _users: BehaviorSubject<User[] | null> = new BehaviorSubject<User[] | null>(null);
    private _roles: BehaviorSubject<Role[] | null> = new BehaviorSubject<Role[] | null>(null);

    /**
     * Getter for users
     */
    get users$(): Observable<User[] | null> {
        return this._users.asObservable();
    }

    /**
     * Getter for roles
     */
    get roles$(): Observable<Role[] | null> {
        return this._roles.asObservable();
    }

    /**
     * Get all users
     */
    getUsers(): Observable<User[]> {
        return this._httpClient.get<User[]>(this._baseUrl).pipe(
            tap((users) => {
                this._users.next(users);
            })
        );
    }

    /**
     * Get available roles
     */
    getRoles(): Observable<Role[]> {
        return this._httpClient.get<Role[]>(`${this._baseUrl}/roles`).pipe(
            tap((roles) => {
                this._roles.next(roles);
            })
        );
    }

    /**
     * Create a new user
     */
    createUser(user: any): Observable<User> {
        return this._httpClient.post<User>(this._baseUrl, user).pipe(
            tap((newUser) => {
                const currentUsers = this._users.value || [];
                this._users.next([...currentUsers, newUser]);
            })
        );
    }

    /**
     * Update an existing user
     */
    updateUser(user: any): Observable<any> {
        return this._httpClient.put(`${this._baseUrl}/${user.id}`, user).pipe(
            tap(() => {
                this.getUsers().subscribe(); // Refresh list
            })
        );
    }

    /**
     * Deactivate a user
     */
    deactivateUser(id: number): Observable<any> {
        return this._httpClient.delete(`${this._baseUrl}/${id}`).pipe(
            tap(() => {
                this.getUsers().subscribe(); // Refresh list
            })
        );
    }

    /**
     * Resend onboarding invitation
     */
    resendInvitation(id: number): Observable<any> {
        return this._httpClient.post(`${this._baseUrl}/resend-invitation/${id}`, {});
    }

    /**
     * Bulk update users status
     */
    bulkUpdateStatus(userIds: number[], isActive: boolean): Observable<any> {
        return this._httpClient.post(`${this._baseUrl}/bulk-status`, { userIds, isActive }).pipe(
            tap(() => this.getUsers().subscribe())
        );
    }

    /**
     * Bulk resend invitations
     */
    bulkResendInvitations(userIds: number[]): Observable<any> {
        return this._httpClient.post(`${this._baseUrl}/bulk-resend`, { userIds });
    }

    /**
     * Bulk update users roles
     */
    bulkUpdateRoles(userIds: number[], roles: string[]): Observable<any> {
        return this._httpClient.post(`${this._baseUrl}/bulk-roles`, { userIds, roles }).pipe(
            tap(() => this.getUsers().subscribe())
        );
    }

    /**
     * Export all users
     */
    exportAllUsers(): Observable<Blob> {
        return this._httpClient.get(`${this._baseUrl}/export`, { responseType: 'blob' });
    }

    /**
     * Export selected users
     */
    exportSelectedUsers(userIds: number[]): Observable<Blob> {
        return this._httpClient.post(`${this._baseUrl}/export-selected`, { userIds }, { responseType: 'blob' });
    }
}
