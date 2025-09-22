import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { OfertaModel } from '../models/oferta.model';
import { CoprodutorModel } from '../models/coprodutor.model';

@Injectable({
    providedIn: 'root',
  })
  export class CoprodutorService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'Coprodutor';
  
    constructor(private http: HttpClient) {}
  
    getCoprodutores(): Observable<CoprodutorModel[]> {
        return this.http.get<CoprodutorModel[]>(`${this.apiUrl}/Coprodutores`);
    }
}