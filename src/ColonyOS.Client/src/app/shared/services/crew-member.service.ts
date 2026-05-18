import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { apiRoutes } from '../constants/api-routes';

@Injectable({
  providedIn: 'root'
})
export class CrewMemberService {
    private http = inject(HttpClient);
    private baseUrl = apiRoutes.dashboard.crew;

    public beginCrewRecovery(crewId: string): Observable<void> {
        return this.http.post<void>(`${this.baseUrl}/${crewId}/begin-recovery`, {});
    }
}
