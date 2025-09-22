import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ProdutoModel } from '../models/produto.model';
import { CabazModel } from '../models/cabaz.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class CatalogoService {
  private apiBaseUrl = environment.apiUrl;
  private apiUrl = `${this.apiBaseUrl}api/catalogo`;

  constructor(private http: HttpClient) {}

  getProdutos(catalogoId: string): Observable<ProdutoModel[]> {
    return this.http.get<ProdutoModel[]>(`${this.apiUrl}/${catalogoId}/produtos`);
  }

  getProduto(catalogoId: string, produtoId: string): Observable<ProdutoModel> {
    return this.http.get<ProdutoModel>(`${this.apiUrl}/${catalogoId}/produto/${produtoId}`);
  }
 
  createProduto(catalogoId: string, produto: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${catalogoId}/produto`, produto);
  }

  deleteProduto(catalogoId: string, produtoId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${catalogoId}/produto/${produtoId}`);
  }

  updateProduto(catalogoId: string, produtoId: string, produto: any): Observable<ProdutoModel> {
    return this.http.put<ProdutoModel>(`${this.apiUrl}/${catalogoId}/produto/${produtoId}`, produto);
  }

  getCabazes(catalogoId: string): Observable<CabazModel[]> {
    return this.http.get<CabazModel[]>(`${this.apiUrl}/${catalogoId}/cabazes`);
  }

  getCabaz(catalogoId: string, cabazId: string): Observable<CabazModel> {
    return this.http.get<CabazModel>(`${this.apiUrl}/${catalogoId}/cabaz/${cabazId}`);
  }

  // createCabaz(catalogoId: string, cabaz: FormData): Observable<CabazModel> {
  //   return this.http.post<CabazModel>(`${this.apiUrl}/${catalogoId}/cabaz`, cabaz);
  // }

  createCabaz(catalogoId: string, cabaz: FormData, produtosId: string[]): Observable<CabazModel> {
    // Adicionar os produtosId como parâmetros separados
    console.log(catalogoId);
    console.log(cabaz);
    console.log(produtosId);

    let params = new HttpParams();
    produtosId.forEach((id) => {
      params = params.append('produtosId', id);
    });

    return this.http.post<CabazModel>(`${this.apiUrl}/${catalogoId}/cabaz`, cabaz, { params });
  }

  deleteCabaz(catalogoId: string, cabazId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${catalogoId}/cabaz/${cabazId}`);
  }

  addProdutoToCabaz(catalogoId: string, cabazId: string, produtoId: string): Observable<ProdutoModel> {
    return this.http.post<ProdutoModel>(`${this.apiUrl}/${catalogoId}/cabaz/${cabazId}/produto/${produtoId}`, null);
  }
}
