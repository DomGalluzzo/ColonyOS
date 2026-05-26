import { Component, DestroyRef, ElementRef, OnInit, ViewChild } from '@angular/core';

import { DashboardApiService } from '../../core/services/dashboard-api.service';
import { ColonyState } from '../../shared/models/colony-state.model';
import { AlertService } from '../../shared/services/alert.service';
import { Alert } from '../../shared/models/alert.model';
import { TaskModel, TaskStatus, UpdateTaskStatusRequest } from '../../shared/models/task-item.model';
import { TasksService } from '../../shared/services/tasks.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ColonyDashboardRealtimeService } from '../../shared/services/colony-dashboard-realtime.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CrewMemberService } from '../../shared/services/crew-member.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  public title = 'ColonyOS';
  public colonyState: ColonyState;
  public isLoading = false;
  public errorMessage: HttpErrorResponse | null = null;
  public selectedAlert: Alert | null = null;
  public selectedTaskId: string | null = null;

  @ViewChild('crewStatusElement') crewStatusElement!: ElementRef;
  @ViewChild('taskQueueElement') taskQueueElement!: ElementRef;

  constructor(
    private readonly dashboardApiService: DashboardApiService,
    private readonly alertService: AlertService,
    private readonly tasksService: TasksService,
    private readonly crewMemberService: CrewMemberService,
    private readonly realtimeDashboardService: ColonyDashboardRealtimeService,
    private readonly destroyRef: DestroyRef
  ) {}

  ngOnInit(): void {
    this.loadInitialDashboard();
    this.realtimeDashboardService.startConnection();
    this.realtimeDashboardService.colonyState$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(state => {
        if (!state) return;

        this.colonyState = state;
      })
  }

  public acknowledgeAlertClicked(alert: Alert): void {
    var existingAlert = this.colonyState.alerts.find(a => a.id === alert.id);
    if (!existingAlert) return;

    this.alertService.acknowledgeAlert(existingAlert.id).subscribe({
      next: () => {
        existingAlert!.acknowledged = true;
      },
      error: error => {
        this.errorMessage = error;
      }
    })
  }

  public beginTask(task: TaskModel): void {
    var updateTaskStatusRequest = {
      taskId: task.id,
      status: TaskStatus.InProgress
    } as UpdateTaskStatusRequest;
    this.tasksService.updateTaskStatus(updateTaskStatusRequest).subscribe({
      next: (updatedTask: TaskModel) => {
        this.colonyState.tasks = this.colonyState.tasks.map(existingTask => 
          existingTask.id === updatedTask.id
            ? updatedTask
            : existingTask
        );
      },
      error: (error) => {
        this.errorMessage = error;
      }
    })
  }

  public selectTaskForAssignment(taskId: string): void {
    this.selectedTaskId = taskId;
    this.scrollToElement(this.crewStatusElement);
  }

  public assignCrewToTask(crewMemberId: string): void {
    if (!this.selectedTaskId) return;

    this.assignCrew(this.selectedTaskId, crewMemberId);
  }

  public reassignCrewToTask(request: { taskId: string; crewMemberId: string; }): void {
    this.assignCrew(request.taskId, request.crewMemberId);
  }

  private assignCrew(taskId: string, crewMemberId: string): void {
    this.scrollToElement(this.taskQueueElement);
    this.tasksService.assignCrewToTask({
      taskId,
      crewMemberId
    }).subscribe({
      next: () => {
        this.selectedTaskId = null;
        this.loadInitialDashboard();
      },
      error: error => {
        this.errorMessage = error;
      }
    });
  }

  public startCrewRecovery(crewMemberId: string): void {
    this.crewMemberService.beginCrewRecovery(crewMemberId).subscribe({
      next: () => {
        this.loadInitialDashboard();
      },
      error: error => {
        this.errorMessage = error;
      }
    })
  }

  public releaseCrewMemberFromTask(taskId: string): void {
    this.tasksService.releaseCrewFromTask(taskId).subscribe({
      next: () => {
        this.selectedTaskId = null;
        this.loadInitialDashboard();
      },
      error: error => {
        this.errorMessage = error;
      }
    });
  }

  private loadInitialDashboard(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.dashboardApiService.getColonyState().subscribe({
      next: (state: ColonyState) => {
        this.colonyState = state;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = error;
        this.isLoading = false;
      }
    })
  }

  private scrollToElement(element: ElementRef): void {
    element.nativeElement.scrollIntoView({
      behavior: 'smooth',
      block: 'start',
      inline: 'nearest'
    });
  }

}
