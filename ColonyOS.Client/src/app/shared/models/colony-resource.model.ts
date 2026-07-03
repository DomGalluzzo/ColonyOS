export interface ColonyResource {
    resourceType: ColonyResourceType;
    title: string;
    percentage: number,
    minThreshold: number | null;
    maxThreshold: number | null;
    isBreached: boolean;
}

export enum ColonyResourceType {
    Oxygen = 1,
    Water,
    Power,
    Food,
    Morale,
    StructuralIntegrity,
    Radiation
}
