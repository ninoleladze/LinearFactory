export interface Supplier {
  id: number;
  name: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  isActive: boolean;
}
export interface PurchaseOrder {
  id: number;
  supplierId: number;
  supplierName?: string;
  orderDate: string;
  expectedDeliveryDate?: string;
  status: string;
  totalAmount: number;
  items: PurchaseOrderItem[];
}
export interface PurchaseOrderItem {
  id: number;
  purchaseOrderId: number;
  productId: number;
  productName?: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}
