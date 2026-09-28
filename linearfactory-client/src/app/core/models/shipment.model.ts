export enum ShipmentStatus { Preparing = 'Preparing', Shipped = 'Shipped', InTransit = 'InTransit', Delivered = 'Delivered' }
export interface Shipment {
  id: number;
  salesOrderId: number;
  orderNumber?: string;
  trackingNumber?: string;
  carrier?: string;
  status: ShipmentStatus;
  shippedDate?: string;
  deliveredDate?: string;
  estimatedDelivery?: string;
  items?: ShipmentItem[];
}
export interface ShipmentItem {
  id: number;
  shipmentId: number;
  salesOrderItemId: number;
  productName?: string;
  quantity: number;
}
