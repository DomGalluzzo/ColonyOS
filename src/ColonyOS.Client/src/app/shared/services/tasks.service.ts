import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { AssignCrewToTaskRequest, CreateTaskRequest, TaskModel, UpdateTaskStatusRequest } from "../models/task-item.model";
import { apiRoutes } from "../constants/api-routes";

@Injectable({
    providedIn: 'root'
})
export class TasksService {
    private http = inject(HttpClient);
    private baseUrl = apiRoutes.dashboard.tasks;

    public getActiveTasks(): Observable<TaskModel[]> {
        return this.http.get<TaskModel[]>(`${this.baseUrl}`);
    }

    public createTask(request: CreateTaskRequest): Observable<TaskModel> {
        return this.http.post<TaskModel>(`${this.baseUrl}`, request);
    }

    public updateTaskStatus(request: UpdateTaskStatusRequest): Observable<TaskModel> {
        return this.http.patch<TaskModel>(`${this.baseUrl}/status`, request);
    }

    public assignCrewToTask(request: AssignCrewToTaskRequest): Observable<TaskModel> {
        return this.http.post<TaskModel>(`${this.baseUrl}/${request.taskId}/assign-crew`, request);
    }

    public releaseCrewFromTask(taskId: string): Observable<void> {
        return this.http.post<void>(
            `${this.baseUrl}/${taskId}/release-crew`,
            {}
        );
    }
}
