import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { OfertaModel } from '../models/oferta.model';

@Injectable({
    providedIn: 'root',
  })
  export class OfertaService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'Oferta';
  
    constructor(private http: HttpClient) {}
  
    getOfertas(amapId : string): Observable<OfertaModel[]> {
        return this.http.get<OfertaModel[]>(`${this.apiUrl}/Ofertas/${amapId}`);
    }

    getOfertaByIdAsync(ofertaId: string | null): Observable<OfertaModel> {
        return this.http.get<OfertaModel>(`${this.apiUrl}/${ofertaId}`);
    }

    getOfertasByProdutorIdAsync(produtorId: string | null): Observable<OfertaModel[]> {
      return this.http.get<OfertaModel[]>(`${this.apiUrl}/OfertasProdutor/${produtorId}`);
    }

    getOfertasByProdutorIdAndPeriodoAsync(produtorId: string | null, periodoId: string | null): Observable<OfertaModel[]> {
      return this.http.get<OfertaModel[]>(`${this.apiUrl}/OfertasProdutor/${produtorId}/${periodoId}`);
    }

    createOferta(oferta: any): Observable<any> {
      return this.http.post<any>(`${this.apiUrl}/CreateOferta`, oferta);
    }
  }