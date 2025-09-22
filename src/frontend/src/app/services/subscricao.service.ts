import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { SubscricaoModel } from '../models/subscricao.model';

@Injectable({
    providedIn: 'root',
  })
  export class SubscricaoService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'Subscricao';
  
    constructor(private http: HttpClient) {}
  
    createSubscricao(subscricao: any): Observable<any> {
      return this.http.post<any>(`${this.apiUrl}/CreateSubscricao`, subscricao);
    }

    getSubscricaoByIdAsync(subscricaoId: string | null): Observable<SubscricaoModel> {
      return this.http.get<SubscricaoModel>(`${this.apiUrl}/${subscricaoId}`);
    }

    getSubscricoes(amapId: string): Observable<SubscricaoModel[]> {
        return this.http.get<SubscricaoModel[]>(`${this.apiUrl}/Subscricoes/amap/${amapId}`);
    }

    getSubscricoesByOfertaIdAsync(ofertaId: string | null): Observable<SubscricaoModel[]> {
      return this.http.get<SubscricaoModel[]>(`${this.apiUrl}/Subscricoes/${ofertaId}`);
    }

    getSubscricoesByCoprodutorIdAsync(coprodutorId: string | null): Observable<SubscricaoModel[]> {
      return this.http.get<SubscricaoModel[]>(`${this.apiUrl}/Subscricoes/Coprodutor/${coprodutorId}`);
    }
  }