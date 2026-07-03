import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CrewMember, CrewRecoveryStateEnum, CrewRoleEnum, CrewSkillEnum } from '../../shared/models/crew-member.model';
import { TaskModel } from '../../shared/models/task-item.model';
import { crewRoleLabels, crewSkillLabels } from '../../shared/constants/enum-display';

@Component({
  selector: 'app-crew',
  templateUrl: './crew.component.html',
  styleUrls: ['./crew.component.scss', '../alerts/alerts.component.scss']
})
export class CrewComponent {
  @Input() crewMembers: CrewMember[];
  @Input() selectedTaskId: string | null;
  @Input() tasks: TaskModel[];
  @Output() crewAssignedToTask = new EventEmitter<string>();
  @Output() crewRecoveryStarted = new EventEmitter<string>();
  @Output() releaseCrewMemberClicked = new EventEmitter<string>();
  @Output() crewReassignedToTask = new EventEmitter<{ taskId: string; crewMemberId: string; }>();

  public recoveryStateEnum = CrewRecoveryStateEnum;
  public selectedReplacementCrewIdByCrewId: Record<string, string> = {};

  get availableCrewMembers(): CrewMember[] {
    return this.crewMembers.filter(crew =>
      crew.isAvailable &&
      crew.fatigue < 100 &&
      crew.recoveryState !== CrewRecoveryStateEnum.Recovering
    ) ?? [];
  }

  public trackByCrewMemberId(index: number, crewMember: CrewMember): string {
    return crewMember.id;
  }

  public getFatigueClass(fatigue: number): string {
    if (fatigue >= 75) {
        return 'text-danger';
    }

    if (fatigue >= 50) {
        return 'text-warning';
    }

    return 'text-success';
  }

  public getCrewSkillName(skill: CrewSkillEnum): string {
    return crewSkillLabels[skill] ?? 'Unknown';
  }

  public getCrewRoleName(role: CrewRoleEnum): string {
    return crewRoleLabels[role] ?? 'Unknown';
  }

  public getCrewStatus(crewMember: CrewMember): string {
    if (crewMember.currentTaskId) {
        return 'Working';
    }

    if (crewMember.recoveryState == this.recoveryStateEnum.Recovering) {
      return 'Recovering';
    }

    if (!crewMember.isAvailable) {
        return 'Unavailable';
    }

    return 'Available';
  }

  public getCrewStatusClass(crewMember: CrewMember): string {
    if (crewMember.currentTaskId) {
        return 'status-chip--working';
    }

    if (crewMember.recoveryState == this.recoveryStateEnum.Recovering) {
      return 'status-chip--recovering';
    }

    if (!crewMember.isAvailable) {
        return 'status-chip--unavailable';
    }

    return 'status-chip--available';
  }

  public assignCrewToTask(crewMember: CrewMember): void {
    if (!this.selectedTaskId || !crewMember.isAvailable) return;

    this.crewAssignedToTask.emit(crewMember.id);
  }

  public beginCrewRecovery(crewId: string): void {
    return this.crewRecoveryStarted.emit(crewId);
  }

  
  public reassignCrew(currentCrewMember: CrewMember): void {
    if (!currentCrewMember.currentTaskId) return;

    const replacementCrewMemberId = this.selectedReplacementCrewIdByCrewId[currentCrewMember.id];

    if (!replacementCrewMemberId) return;

    this.crewReassignedToTask.emit({
      taskId: currentCrewMember.currentTaskId,
      crewMemberId: replacementCrewMemberId
    });

    this.selectedReplacementCrewIdByCrewId[currentCrewMember.id] = '';
  }

  public releaseCrew(taskId: string): void {
    this.releaseCrewMemberClicked.emit(taskId);
  }
}
