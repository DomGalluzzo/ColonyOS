import { CrewRoleEnum, CrewSkillEnum } from '../models/crew-member.model';
import { TargetSystem, TaskPriority, TaskStatus, TaskType } from '../models/task-item.model';

export type SelectOption<T> = {
  label: string;
  value: T;
};

export const taskStatusMeta: Record<TaskStatus, { label: string; class: string }> = {
  [TaskStatus.Pending]: { label: 'Pending', class: 'text-light' },
  [TaskStatus.InProgress]: { label: 'In Progress', class: 'text-info' },
  [TaskStatus.Completed]: { label: 'Completed', class: 'text-success' },
  [TaskStatus.Cancelled]: { label: 'Cancelled', class: 'text-danger' },
  [TaskStatus.Failed]: { label: 'Failed', class: 'text-danger' },
  [TaskStatus.Assigned]: { label: 'Assigned', class: 'text-info' }
};

export const taskTypeOptions: SelectOption<TaskType>[] = [
  { label: 'Maintenance', value: TaskType.Maintenance },
  { label: 'Investigation', value: TaskType.Investigation },
  { label: 'Emergency Response', value: TaskType.EmergencyResponse }
];

export const taskPriorityOptions: SelectOption<TaskPriority>[] = [
  { label: 'Low', value: TaskPriority.Low },
  { label: 'Medium', value: TaskPriority.Medium },
  { label: 'High', value: TaskPriority.High },
  { label: 'Critical', value: TaskPriority.Critical }
];

export const targetSystemOptions: SelectOption<TargetSystem>[] = [
  { label: 'Oxygen', value: TargetSystem.Oxygen },
  { label: 'Water', value: TargetSystem.Water },
  { label: 'Power', value: TargetSystem.Power },
  { label: 'Food', value: TargetSystem.Food },
  { label: 'Habitat', value: TargetSystem.Habitat },
  { label: 'Radiation', value: TargetSystem.Radiation }
];

export const crewSkillLabels: Record<CrewSkillEnum, string> = {
  [CrewSkillEnum.ElectricalRepair]: 'Electrical Repair',
  [CrewSkillEnum.MechanicalRepair]: 'Mechanical Repair',
  [CrewSkillEnum.LifeSupportSystems]: 'Life Support Systems',
  [CrewSkillEnum.MedicalTreatment]: 'Medical Treatment',
  [CrewSkillEnum.EVAOperations]: 'EVA Operations',
  [CrewSkillEnum.ResearchAnalysis]: 'Research Analysis',
  [CrewSkillEnum.Agriculture]: 'Agriculture',
  [CrewSkillEnum.Robotics]: 'Robotics',
  [CrewSkillEnum.StructuralEngineering]: 'Structural Engineering',
  [CrewSkillEnum.RadiationMitigation]: 'Radiation Mitigation',
  [CrewSkillEnum.Communications]: 'Communications',
  [CrewSkillEnum.Navigation]: 'Navigation',
  [CrewSkillEnum.ResourceOptimization]: 'Resource Optimization',
  [CrewSkillEnum.EmergencyResponse]: 'Emergency Response',
  [CrewSkillEnum.SoftwareSystems]: 'Software Systems'
};

export const crewRoleLabels: Record<CrewRoleEnum, string> = {
  [CrewRoleEnum.Commander]: 'Commander',
  [CrewRoleEnum.Engineer]: 'Engineer',
  [CrewRoleEnum.Scientist]: 'Scientist',
  [CrewRoleEnum.Medic]: 'Medic',
  [CrewRoleEnum.Technician]: 'Technician',
  [CrewRoleEnum.Pilot]: 'Pilot',
  [CrewRoleEnum.SecurityOfficer]: 'Security Officer',
  [CrewRoleEnum.Botanist]: 'Botanist',
  [CrewRoleEnum.OperationsSpecialist]: 'Operations Specialist'
};
