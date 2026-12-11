export interface Customer {
  id: number;
  name: string;
  email?: string;
  phone?: string;
  address?: string;
  taxNumber?: string;
  isActive: boolean;
}
export interface SalesOrder {
  id: number;
  orderNumber: string;
  customerId: number;
  customerName?: string;
  status: string;
  orderDate: string;
  expectedDeliveryDate?: string;
  totalAmount: number;
  notes?: string;
  items?: SalesOrderItem[];
}
export interface SalesOrderItem {
  id: number;
  salesOrderId: number;
  productId: number;
  productName?: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}
export interface SalesReport {
  period: string;
  totalOrders: number;
  totalRevenue: number;
  averageOrderValue: number;
}
export interface CreateSalesOrderRequest {
  customerId: number | null;
  shippingAddressId?: number | null;
  orderDate?: string;
  notes?: string | null;
  items: { productId: number; quantity: number; discount: number }[];
}
