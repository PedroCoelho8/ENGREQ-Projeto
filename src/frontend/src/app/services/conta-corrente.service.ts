import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { CoprodutorModel } from "../models/coprodutor.model";

@Injectable({
    providedIn: 'root',
  })
  export class ContaCorrenteService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'ContaCorrente';
  
    constructor(private http: HttpClient) {}
  
    atualizarContasCorrentes(): Observable<CoprodutorModel[]> {
        return this.http.put<CoprodutorModel[]>(`${this.apiUrl}/AtualizarContasCorrentes`, null);
    }
}