export enum MachineStatus { Idle = 'Idle', Running = 'Running', Maintenance = 'Maintenance', Offline = 'Offline' }
export interface Machine {
  id: number;
  name: string;
  serialNumber: string;
  machineTypeId: number;
  machineTypeName?: string;
  productionLineId?: number;
  productionLineName?: string;
  status: MachineStatus;
  purchaseDate?: string;
  lastMaintenanceDate?: string;
}
export interface MachineType { id: number; name: string; description?: string; }
export interface MachineTelemetry {
  id: number;
  machineId: number;
  temperature: number;
  vibration: number;
  powerConsumption: number;
  timestamp: string;
}
