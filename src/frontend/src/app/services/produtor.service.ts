import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ProdutorModel } from '../models/produtor.model';
import { CatalogoModel } from '../models/catalogo.model';

@Injectable({
    providedIn: 'root',
  })
  export class ProdutorService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'api/produtor';
  
    constructor(private http: HttpClient) {}
  
    getProdutores(): Observable<ProdutorModel[]> {
        return this.http.get<ProdutorModel[]>(`${this.apiUrl}/Produtores`);
    }

    getCatalogo(produtorId: string): Observable<CatalogoModel> {
      return this.http.get<CatalogoModel>(`${this.apiUrl}/${produtorId}/catalogo`);
    }
}