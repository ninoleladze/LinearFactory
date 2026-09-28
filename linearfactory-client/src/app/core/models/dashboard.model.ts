export interface ProductionOverview {
  activeOrders: number;
  completionPercentage: number;
  dailyOutput: number;
  totalOrders: number;
}
export interface MachineStatusSummary {
  running: number;
  idle: number;
  maintenance: number;
  offline: number;
}
export interface InventoryAlert {
  productId: number;
  productName: string;
  currentQuantity: number;
  minimumStock: number;
}
export interface SalesSummary {
  ordersToday: number;
  ordersThisWeek: number;
  ordersThisMonth: number;
  revenueToday: number;
  revenueThisWeek: number;
  revenueThisMonth: number;
}
export interface RevenueReport {
  period: string;
  revenue: number;
  cost: number;
  profit: number;
  margin: number;
}
