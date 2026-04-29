import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_BASE_URL } from 'app/app.config';
import { toCamelCase } from 'app/core/utils/case-utils';
import { Observable, map, shareReplay, tap } from 'rxjs';

export interface LookupData {
    contactTypes: any[];
    relationshipTypes: any[];
    customerTypes: any[];
    businessTypes: any[];
    taxAgents: any[];
    tradingStatuses: any[];
    staff: any[];
    jobTypes: any[];
    jobStatusMasters: any[];
    jobTypeStatusMappings: any[];
    customers?: any[];
    fsNoteMasters?: any[];
}

@Injectable({
    providedIn: 'root'
})
export class LookupService {
    private _httpClient = inject(HttpClient);
    private _baseUrl = inject(API_BASE_URL);
    private _lastFetchTime: number = 0;
    private _cachedData: LookupData | null = null;
    private _lookups$: Observable<LookupData> | null = null;

    /**
     * Get all lookups
     */
    getLookups(): Observable<LookupData> {
        const currentTime = Date.now();
        const cacheDuration = 60 * 60 * 1000; // 1 hour

        // If we have cached data and it's not expired, return it
        if (this._cachedData && (currentTime - this._lastFetchTime < cacheDuration)) {
            return new Observable<LookupData>(subscriber => {
                subscriber.next(this._cachedData!);
                subscriber.complete();
            });
        }

        // Otherwise fetch fresh data
        return this._httpClient.get<any>(`${this._baseUrl}/api/lookups`).pipe(
            map(data => toCamelCase(data) as LookupData),
            tap(data => {
                this._cachedData = data;
                this._lastFetchTime = currentTime;
            }),
            shareReplay(1)
        );
    }
}
