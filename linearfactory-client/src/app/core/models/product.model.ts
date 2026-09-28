export interface Product {
  id: number;
  name: string;
  sku: string;
  description?: string;
  unitCost: number;
  sellingPrice: number;
  leadTimeDays: number;
  isActive: boolean;
  categoryId: number;
  categoryName?: string;
}
export interface ProductCategory {
  id: number;
  name: string;
  description?: string;
  parentCategoryId?: number;
}
export interface BomItem {
  id: number;
  productId: number;
  componentId: number;
  componentName?: string;
  quantity: number;
}
export interface BomTreeNode {
  productId: number;
  productName: string;
  quantity: number;
  children: BomTreeNode[];
}
