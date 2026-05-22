import { Component, EventEmitter, Input, Output } from '@angular/core';
import { TaskModel, TaskPriority, TaskStatus } from '../../../shared/models/task-item.model';
import { taskStatusMeta } from '../../../shared/constants/enum-display';

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.component.html',
  styleUrls: ['./tasks.component.scss', '../../alerts/alerts.component.scss']
})
export class TasksComponent {
  @Input() tasks: TaskModel[];
  @Output() taskBeginClicked = new EventEmitter<TaskModel>();
  @Output() taskAssignClicked = new EventEmitter<string>();

  public taskPriority = TaskPriority;
  public taskStatus = TaskStatus;
  public readonly taskStatusMeta = taskStatusMeta;

  trackByTaskId(index: number, task: TaskModel) {
    return task.id;
  }

  public beginTask(task: TaskModel): void {
    this.taskBeginClicked.emit(task);
  }

  public assignTaskClicked(task: TaskModel): void {
    this.taskAssignClicked.emit(task.id);
  }
}
