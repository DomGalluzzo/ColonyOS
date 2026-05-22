import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Alert } from '../models/alert.model';
import { apiRoutes } from '../constants/api-routes';

@Injectable({
  providedIn: 'root'
})
export class AlertService {
    private http = inject(HttpClient);
    private baseUrl = apiRoutes.dashboard.alerts;

    getAlerts(): Observable<Alert[]> {
        return this.http.get<Alert[]>(this.baseUrl);
    }

    acknowledgeAlert(id: string): Observable<void> {
        return this.http.post<void>(`${this.baseUrl}/${id}/acknowledge`, {});
    }
}
