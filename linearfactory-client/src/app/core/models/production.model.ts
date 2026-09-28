export enum OrderStatus { Draft = 'Draft', Confirmed = 'Confirmed', Processing = 'Processing', Shipped = 'Shipped', Delivered = 'Delivered', Cancelled = 'Cancelled' }
export interface ProductionOrder {
  id: number;
  orderNumber: string;
  productId: number;
  productName?: string;
  quantity: number;
  status: string;
  assignedEmployeeId?: number;
  employeeName?: string;
  plannedStartDate: string;
  plannedEndDate: string;
  actualStartDate?: string;
  completedDate?: string;
  steps?: ProductionStep[];
}
export interface ProductionStep {
  id: number;
  productionOrderId: number;
  stepName: string;
  sequenceOrder: number;
  isCompleted: boolean;
  machineId?: number;
  machineName?: string;
  estimatedDurationMinutes: number;
}
