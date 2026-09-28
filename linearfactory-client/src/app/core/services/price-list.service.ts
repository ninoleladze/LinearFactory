import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PriceList, PriceListItem } from '../models/price-list.model';

@Injectable({ providedIn: 'root' })
export class PriceListService {
  private apiUrl = `${environment.apiUrl}/pricelists`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<PriceList[]> { return this.http.get<PriceList[]>(this.apiUrl); }
  getById(id: number): Observable<PriceList> { return this.http.get<PriceList>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<PriceList>): Observable<PriceList> { return this.http.post<PriceList>(this.apiUrl, dto); }
  update(id: number, dto: Partial<PriceList>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  addItem(id: number, dto: Partial<PriceListItem>): Observable<PriceListItem> {
    return this.http.post<PriceListItem>(`${this.apiUrl}/${id}/items`, dto);
  }

  updatePrice(listId: number, itemId: number, dto: { price: number; minQuantity?: number }): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${listId}/items/${itemId}`, dto);
  }

  getActive(): Observable<PriceList[]> {
    return this.http.get<PriceList[]>(`${this.apiUrl}/active`);
  }

  getProductPrice(productId: number): Observable<PriceListItem> {
    return this.http.get<PriceListItem>(`${this.apiUrl}/product-price/${productId}`);
  }
}
