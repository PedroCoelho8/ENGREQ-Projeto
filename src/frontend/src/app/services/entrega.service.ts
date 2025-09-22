import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { EntregaModel } from '../models/entrega.model';

@Injectable({
    providedIn: 'root',
  })
  export class EntregaService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'Entrega';

    constructor(private http: HttpClient) {}

    getEntregas(): Observable<EntregaModel[]> {
        return this.http.get<EntregaModel[]>(`${this.apiUrl}/Entregas`);
    }

    getEntregasByData(data: any): Observable<EntregaModel[]> {
        return this.http.get<EntregaModel[]>(`${this.apiUrl}/Entregas/${data}`);
    }
    getDeliveryById(deliveryId: string): Observable<any> {
      return this.http.get<any>(`${this.apiUrl}/${deliveryId}`);
    }

    updateProdutosQuantidadesEntrega(entrega: EntregaModel): Observable<EntregaModel> {
        return this.http.put<EntregaModel>(`${this.apiUrl}/UpdateEntrega`, entrega);
    }
}
