import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { NotificacaoModel } from '../models/notificacao.model';

@Injectable({
  providedIn: 'root',
})
export class NotificacaoService {
  private apiUrl = 'http://localhost:8080/api/notificacao';

  constructor(private http: HttpClient) {}

  getNotificacoes(): Observable<NotificacaoModel[]> {
    return this.http.get<NotificacaoModel[]>(this.apiUrl);
  }

  getNotificacaoById(id: string): Observable<NotificacaoModel> {
    return this.http.get<NotificacaoModel>(`${this.apiUrl}/${id}`);
  }
}
