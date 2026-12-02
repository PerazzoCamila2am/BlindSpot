export const interventionTypes = [
  { value: 'SidewalkRepair', label: 'Reparación de vereda' },
  { value: 'RoadConstruction', label: 'Obra vial' },
  { value: 'UtilityMaintenance', label: 'Mantenimiento de servicios' },
  { value: 'RampConstruction', label: 'Construcción de rampa' },
  { value: 'EmergencyWork', label: 'Obra de emergencia' },
  { value: 'Other', label: 'Otra intervención' }
]

const segmentTypes: Record<string, string> = {
  Sidewalk: 'Vereda',
  PedestrianCrossing: 'Cruce peatonal',
  Ramp: 'Rampa',
  Stairs: 'Escalera',
  PedestrianPath: 'Sendero peatonal',
  BuildingAccess: 'Acceso a establecimiento'
}

export function segmentLabel(type: string): string {
  return segmentTypes[type] ?? type
}

export function interventionLabel(type: string): string {
  return interventionTypes.find(item => item.value === type)?.label ?? type
}
