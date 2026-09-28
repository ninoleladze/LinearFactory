export interface PriceList {
  id: number;
  name: string;
  validFrom: string;
  validTo?: string;
  isActive: boolean;
  items?: PriceListItem[];
}
export interface PriceListItem {
  id: number;
  priceListId: number;
  productId: number;
  productName?: string;
  price: number;
  minQuantity: number;
}
