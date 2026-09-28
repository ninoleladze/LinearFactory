export interface InventoryItem {
  id: number;
  productId: number;
  productName?: string;
  warehouseZoneId: number;
  zoneName?: string;
  warehouseName?: string;
  quantity: number;
  minimumStock: number;
  maximumStock?: number;
  unitOfMeasure: string;
}
export interface Warehouse { id: number; name: string; location: string; totalCapacity: number; managerId?: number; managerName?: string; }
export interface WarehouseZone { id: number; warehouseId: number; name: string; capacity: number; }
export interface InventoryTransaction {
  id: number;
  inventoryItemId: number;
  transactionType: string;
  quantity: number;
  performedById?: number;
  timestamp: string;
  notes?: string;
}
