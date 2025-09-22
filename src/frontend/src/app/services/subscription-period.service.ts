import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SubscriptionPeriodModel } from '../models/subscription-period.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SubscriptionPeriodService {
  private apiBaseUrl = environment.apiUrl;
  private apiUrl = this.apiBaseUrl + 'SubscriptionPeriod';

  constructor(private http: HttpClient) {}

  getSubscriptionPeriods(amapId: string): Observable<SubscriptionPeriodModel[]> {
    return this.http.get<SubscriptionPeriodModel[]>(`${this.apiUrl}/SubscriptionPeriods/${amapId}`);
  }

  getCurrentSubscriptionPeriod(amapId: string): Observable<SubscriptionPeriodModel> {
    return this.http.get<SubscriptionPeriodModel>(`${this.apiUrl}/CurrentSubscriptionPeriod/${amapId}`);
  }

  //Not used for now
  // getSubscriptionPeriodById(id: string): Observable<SubscriptionPeriodModel> {
  //   return this.http.get<SubscriptionPeriodModel>(`${this.apiUrl}/${id}`);
  // }

  createPeriod(period: any): Observable<any> {
    console.log(period);
    return this.http.post<any>(`${this.apiUrl}/CreateSubscriptionPeriod`, period);
  }
}
