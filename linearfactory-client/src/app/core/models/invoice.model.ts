export enum InvoiceStatus { Draft = 'Draft', Sent = 'Sent', Paid = 'Paid', Overdue = 'Overdue', Cancelled = 'Cancelled' }
export interface Invoice {
  id: number;
  invoiceNumber: string;
  salesOrderId: number;
  customerId: number;
  customerName?: string;
  issueDate: string;
  dueDate: string;
  status: InvoiceStatus;
  totalAmount: number;
  paidAmount: number;
  items?: InvoiceItem[];
}
export interface InvoiceItem {
  id: number;
  invoiceId: number;
  productId: number;
  productName?: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}
export interface Payment {
  id: number;
  invoiceId: number;
  invoiceNumber?: string;
  amount: number;
  paymentDate: string;
  paymentMethod: string;
  status: string;
  notes?: string;
}
