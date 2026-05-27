import { Component, Input } from '@angular/core';
import { ColonyState } from '../../shared/models/colony-state.model';
import { ColonyResource, ColonyResourceType } from '../../shared/models/colony-resource.model';
import { TaskModel, TaskStatus } from '../../shared/models/task-item.model';

type ResourceGroup = {
  label: string;
  resources: ColonyResource[];
};

type ResourceGroupDefinition = {
  label: string;
  resourceTypes: ColonyResourceType[];
};

@Component({
  selector: 'app-colony-state',
  templateUrl: './colony-state.component.html',
  styleUrls: ['./colony-state.component.scss']
})
export class ColonyStateComponent {
  @Input() colonyState: ColonyState;

  public readonly taskStatusEnum = TaskStatus;
  private readonly resourceGroupDefinitions: ResourceGroupDefinition[] = [
    {
      label: 'Life Support',
      resourceTypes: [
        ColonyResourceType.Oxygen,
        ColonyResourceType.Water,
        ColonyResourceType.Food
      ]
    },
    {
      label: 'Infrastructure',
      resourceTypes: [
        ColonyResourceType.Power,
        ColonyResourceType.StructuralIntegrity
      ]
    },
    {
      label: 'Crew Conditions',
      resourceTypes: [
        ColonyResourceType.Morale
      ]
    },
    {
      label: 'Environmental Hazards',
      resourceTypes: [
        ColonyResourceType.Radiation
      ]
    }
  ];

  public get resourceGroups(): ResourceGroup[] {
    const resources = this.colonyState?.resources ?? [];

    return this.resourceGroupDefinitions
      .map(group => ({
        label: group.label,
        resources: resources.filter(resource => group.resourceTypes.includes(resource.resourceType))
      }))
      .filter(group => group.resources.length > 0);
  }

  public isBelowMin(resource: ColonyResource): boolean {
    return resource.minThreshold !== null && resource.percentage < resource.minThreshold;
  }

  public isAboveMax(resource: ColonyResource): boolean {
    return resource.maxThreshold !== null && resource.percentage > resource.maxThreshold;
  }

  public getResourceStatus(resource: ColonyResource): 'critical-low' | 'warning-low' | 'normal' | 'warning-high' | 'critical-high' {
    const thresholdBuffer = 10;

    if (resource.minThreshold !== null) {
      if (resource.percentage < resource.minThreshold) {
        return 'critical-low';
      }

      if (resource.percentage <= resource.minThreshold + thresholdBuffer) {
        return 'warning-low';
      }
    }

    if (resource.maxThreshold !== null) {
      if (resource.percentage > resource.maxThreshold) {
        return 'critical-high';
      }

      if (resource.percentage >= resource.maxThreshold - thresholdBuffer) {
        return 'warning-high';
      }
    }

    return 'normal';
  }

  public isResourceBeingRepaired(resource: ColonyResource): boolean {
    return this.colonyState.tasks?.some(task => 
      task.resourceType === resource.resourceType &&
      task.status === this.taskStatusEnum.InProgress &&
      task.assignedCrewMemberId
    ) ?? false;
  }

  public trackByResourceGroup(index: number, group: ResourceGroup): string {
    return group.label;
  }

  public trackByResourceType(index: number, resource: ColonyResource): ColonyResourceType {
    return resource.resourceType;
  }

  public getRelatedTask(resource: ColonyResource): TaskModel | void {
    var task = this.colonyState.tasks.find(task => task.resourceType === resource.resourceType && task.status === this.taskStatusEnum.InProgress);
    if (!task) return;

    return task;
  }
}
