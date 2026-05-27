import { ColonyResourceType } from "./colony-resource.model";

export enum TaskType {
  Maintenance = 1,
  Investigation,
  EmergencyResponse
}

export enum TaskPriority {
  Low = 1,
  Medium,
  High,
  Critical
}

export enum TaskStatus {
  Pending = 1,
  InProgress,
  Completed,
  Cancelled,
  Failed,
  Assigned
}

export enum TargetSystem {
  Oxygen = 1,
  Water,
  Power,
  Food,
  Habitat,
  Radiation
}

export interface TaskModel {
  id: string;
  title: string;
  description?: string | null;
  taskType: TaskType;
  targetSystem?: TargetSystem | null;
  resourceType: ColonyResourceType;
  taskPriority: TaskPriority;
  status: TaskStatus;
  estimatedTimeRemainingMinutes: number;
  createdAtUtc: string;
  startedAtUtc?: string | null;
  completedAtUtc?: string | null;
  sourceAlertId?: string | null;
  assignedCrewMemberId?: string | null;
  progressPercentage?: number | null;
}

export interface CreateTaskRequest {
  title: string;
  description?: string | null;
  taskType: TaskType;
  targetSubsystem?: TargetSystem | null;
  taskPriority: TaskPriority;
  estimatedDurationMinutes: number;
  sourceAlertId?: string | null;
}

export interface UpdateTaskStatusRequest {
  taskId: string;
  status: TaskStatus;
}

export interface AssignCrewToTaskRequest {
  taskId: string;
  crewMemberId: string;
}
