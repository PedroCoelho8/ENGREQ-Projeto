import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { AmapModel } from "../models/amap.model";
import { Observable } from "rxjs";

@Injectable({
  providedIn: 'root',
})
export class AmapService {
  private apiBaseUrl = environment.apiUrl;
  private apiUrl = this.apiBaseUrl + 'Amap';

  public amapId!: string;

  constructor(private http: HttpClient) {}

  getAmaps(): Observable<AmapModel[]> {
    return this.http.get<AmapModel[]>(`${this.apiUrl}/Amaps`);
  }

  setAmapId(amapId : string) {
    this.amapId = amapId;
  }
}