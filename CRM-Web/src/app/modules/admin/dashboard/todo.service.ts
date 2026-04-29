import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_BASE_URL } from 'app/app.config';
import { BehaviorSubject, Observable, take, tap } from 'rxjs';

export interface UserTodo {
    id: number;
    userId: number;
    note: string;
    isCompleted: boolean;
    dueDate: string | null;
    priority: number;
    createdDateTime: string;
}

@Injectable({ providedIn: 'root' })
export class TodoService {
    private _baseUrl = inject(API_BASE_URL);
    private _httpClient = inject(HttpClient);
    private _todos: BehaviorSubject<UserTodo[]> = new BehaviorSubject<UserTodo[]>([]);
    private _lastFetchTime: number = 0;

    /**
     * Getter for todos
     */
    get todos$(): Observable<UserTodo[]> {
        return this._todos.asObservable();
    }

    /**
     * Get todos for the current user
     * @param forceRefresh If true, will fetch from API regardless of cache
     */
    getTodos(forceRefresh: boolean = false): Observable<UserTodo[]> {
        const currentTime = Date.now();
        const cacheDuration = 3 * 60 * 1000; // 3 minutes in milliseconds

        // If data is within the 3-minute window and we are not forcing a refresh, return cache
        if (currentTime - this._lastFetchTime < cacheDuration && !forceRefresh && this._todos.value.length > 0) {
            return this.todos$.pipe(take(1));
        }

        return this._httpClient.get<UserTodo[]>(`${this._baseUrl}/api/UserTodos`).pipe(
            tap((todos) => {
                this._lastFetchTime = currentTime;
                this._todos.next(todos);
            })
        );
    }

    /**
     * Create a new todo
     *
     * @param note
     */
    createTodo(todo: { note: string; dueDate?: string | null; priority?: number }): Observable<UserTodo> {
        return this._httpClient.post<UserTodo>(`${this._baseUrl}/api/UserTodos`, todo).pipe(
            tap((newTodo) => {
                const currentTodos = this._todos.value;
                this._todos.next([newTodo, ...currentTodos]);
            })
        );
    }

    /**
     * Update an existing todo
     *
     * @param todo
     */
    updateTodo(todo: { id: number; note: string; isCompleted: boolean; dueDate?: string | null; priority?: number }): Observable<any> {
        return this._httpClient.put(`${this._baseUrl}/api/UserTodos`, todo).pipe(
            tap(() => {
                const currentTodos = this._todos.value;
                const index = currentTodos.findIndex((t) => t.id === todo.id);
                if (index !== -1) {
                    currentTodos[index] = { ...currentTodos[index], ...todo };
                    this._todos.next([...currentTodos]);
                }
            })
        );
    }

    /**
     * Delete a todo
     *
     * @param id
     */
    deleteTodo(id: number): Observable<any> {
        return this._httpClient.delete(`${this._baseUrl}/api/UserTodos/${id}`).pipe(
            tap(() => {
                const currentTodos = this._todos.value;
                const index = currentTodos.findIndex((t) => t.id === id);
                if (index !== -1) {
                    currentTodos.splice(index, 1);
                    this._todos.next([...currentTodos]);
                }
            })
        );
    }
}
