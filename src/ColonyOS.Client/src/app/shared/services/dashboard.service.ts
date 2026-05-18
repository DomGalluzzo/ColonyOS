import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { ColonyState } from "../models/colony-state.model";
import { apiRoutes } from "../constants/api-routes";

@Injectable({
    providedIn: 'root'
})
export class DashboardService {
    private http = inject(HttpClient);

    getState(): Observable<ColonyState> {
        return this.http.get<ColonyState>(apiRoutes.dashboard.state);
    }
}
