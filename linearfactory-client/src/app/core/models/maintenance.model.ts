export interface MaintenanceRecord {
  id: number;
  machineId: number;
  machineName?: string;
  performedById?: number;
  performedByName?: string;
  maintenanceDate: string;
  description: string;
  cost?: number;
  nextScheduledDate?: string;
}
export interface MaintenanceSchedule {
  id: number;
  machineId: number;
  machineName?: string;
  frequencyDays: number;
  lastServiceDate?: string;
  nextServiceDate: string;
  notes?: string;
}
