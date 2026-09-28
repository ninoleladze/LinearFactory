import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Product, ProductCategory, BomTreeNode } from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private apiUrl = `${environment.apiUrl}/products`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Product[]> { return this.http.get<Product[]>(this.apiUrl); }
  getById(id: number): Observable<Product> { return this.http.get<Product>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Product>): Observable<Product> { return this.http.post<Product>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Product>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  getBomTree(id: number): Observable<BomTreeNode> { return this.http.get<BomTreeNode>(`${this.apiUrl}/${id}/bom-tree`); }
  getByCategory(categoryId: number): Observable<Product[]> { return this.http.get<Product[]>(`${this.apiUrl}/by-category/${categoryId}`); }
  getCategories(): Observable<ProductCategory[]> { return this.http.get<ProductCategory[]>(`${environment.apiUrl}/productcategories`); }
  createCategory(dto: Partial<ProductCategory>): Observable<ProductCategory> { return this.http.post<ProductCategory>(`${environment.apiUrl}/productcategories`, dto); }
  updateCategory(id: number, dto: Partial<ProductCategory>): Observable<void> { return this.http.put<void>(`${environment.apiUrl}/productcategories/${id}`, dto); }
  deleteCategory(id: number): Observable<void> { return this.http.delete<void>(`${environment.apiUrl}/productcategories/${id}`); }
}
