import { Component, DestroyRef, EventEmitter, Input, OnInit, Output } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';
import { TaskFormModel } from '../../../shared/models/task-form.model';
import { CreateTaskRequest, TargetSystem, TaskModel, TaskPriority, TaskType } from '../../../shared/models/task-item.model';
import { Alert } from '../../../shared/models/alert.model';
import { TasksService } from '../../../shared/services/tasks.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { targetSystemOptions, taskPriorityOptions, taskTypeOptions } from '../../../shared/constants/enum-display';

@Component({
  selector: 'app-tasks-form',
  templateUrl: './tasks-form.component.html',
  styleUrl: './tasks-form.component.scss'
})
export class TasksFormComponent implements OnInit {
  @Input() alert: Alert | null = null;
  @Output() taskCreated = new EventEmitter<boolean>();
  @Output() closeTaskModel = new EventEmitter<null>();

  public form!: FormGroup<TaskFormModel>;
  public tasks: TaskModel[] = [];

  readonly taskTypeOptions = taskTypeOptions;
  readonly priorityOptions = taskPriorityOptions;
  readonly subsystemOptions = targetSystemOptions;

  constructor(private readonly fb: FormBuilder,
    private readonly taskService: TasksService,
    private readonly destroyRef: DestroyRef
  ) {};

  ngOnInit(): void {
    this.initializeForm();
    this.registerFormBehavior();
  }

  get title(): FormControl<string> {
    return this.form.controls.title;
  }

  get description(): FormControl<string> {
    return this.form.controls.description;
  }

  get taskType(): FormControl<TaskType> {
    return this.form.controls.taskType;
  }

  get targetSubsystem(): FormControl<TargetSystem> {
    return this.form.controls.targetSubsystem;
  }

  get priority(): FormControl<TaskPriority> {
    return this.form.controls.priority;
  }

  get estimatedDurationMinutes(): FormControl<number> {
    return this.form.controls.estimatedDurationMinutes;
  }

  get sourceAlertId(): FormControl<string | null> {
    return this.form.controls.sourceAlertId;
  }

  public submit(): void {
    this.form.markAllAsTouched();

    if (this.form.invalid) {
      return;
    }

    const request: CreateTaskRequest = {
      title: this.title.value,
      description: this.description.value,
      taskType: this.taskType.value,
      targetSubsystem: this.targetSubsystem.value,
      taskPriority: this.priority.value,
      estimatedDurationMinutes: this.estimatedDurationMinutes.value,
      sourceAlertId: this.sourceAlertId.value
    };

    this.taskService.createTask(request).subscribe({
      next: createdTask => {
        this.tasks.push(createdTask);
        this.form.reset(this.getDefaultFormValue());
        this.taskCreated.emit(true);
      },
      error: error => {
        console.error('Failed to create task', error);
        this.taskCreated.emit(false);
      }
    });
  }

  public closeCreateTask(): void {
    this.closeTaskModel.emit();
  }

  private initializeForm(): void {
    const defaultValue = this.getDefaultFormValue();

    this.form = this.fb.group<TaskFormModel>({
      title: this.fb.nonNullable.control(defaultValue.title, [Validators.required, Validators.maxLength(120)]),
      description: this.fb.nonNullable.control(defaultValue.description, [Validators.maxLength(1000)]),
      taskType: this.fb.nonNullable.control(defaultValue.taskType, [Validators.required]),
      targetSubsystem: this.fb.nonNullable.control<TargetSystem>(defaultValue.targetSubsystem),
      priority: this.fb.nonNullable.control(defaultValue.priority, [Validators.required]),
      estimatedDurationMinutes: this.fb.nonNullable.control<number>(defaultValue.estimatedDurationMinutes, [Validators.required, Validators.min(1)]),
      sourceAlertId: this.fb.control<string | null>(null)
    },
    {
      validators: [this.maintenanceRequiresSubsystemValidator()]
    })
  };

  private registerFormBehavior(): void {
    this.taskType.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((taskTypeValue: TaskType) => {
        if (taskTypeValue === TaskType.EmergencyResponse) {
          this.priority.setValue(TaskPriority.Critical);
        }

        if (taskTypeValue !== TaskType.Maintenance) {
          this.targetSubsystem.setValue(TargetSystem.Radiation);
        }

        this.form.updateValueAndValidity();
      })
  }

  private getDefaultFormValue(): {
    title: string;
    description: string;
    taskType: TaskType;
    targetSubsystem: TargetSystem;
    priority: TaskPriority;
    estimatedDurationMinutes: number;
    sourceAlertId: string | null;
  } {
    return {
      title: '',
      description: '',
      taskType: TaskType.Maintenance,
      targetSubsystem: TargetSystem.Radiation,
      priority: TaskPriority.Medium,
      estimatedDurationMinutes: 30,
      sourceAlertId: null
    };
  }

  private maintenanceRequiresSubsystemValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const taskTypeValue = control.get('taskType')?.value as TaskType | null;
      const targetSubsystemValue = control.get('targetSubsystem')?.value as TargetSystem | null;

      if (taskTypeValue === TaskType.Maintenance && targetSubsystemValue == null) {
        return {
          subsystemRequiredForMaintenance: true
        };
      }
      return null;
    }
  }
}
