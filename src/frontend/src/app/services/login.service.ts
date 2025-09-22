import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { BehaviorSubject, Observable, tap } from "rxjs";
import { CoprodutorModel } from "../models/coprodutor.model";
import { ProdutorModel } from "../models/produtor.model";
import { GestorModel } from "../models/gestor.model";
import { Role } from "../models/Constant/role.constant";
import { UserModel } from "../models/user.model";
import { UntypedFormBuilder } from "@angular/forms";

@Injectable({
    providedIn: 'root',
  })
  export class LoginService {
    private apiBaseUrl = environment.apiUrl;
    private apiUrl = this.apiBaseUrl + 'api/Auth';

    private currentRoleSubject = new BehaviorSubject<Role | null>(null);
    public currentRole$ = this.currentRoleSubject.asObservable();
    public role : Role | null;

    public logedProdutor: ProdutorModel | null;
    public logedCoprodutor: CoprodutorModel | null;
    public logedGestor: GestorModel| null;
  
    constructor(private http: HttpClient) {
        this.logedCoprodutor = null;
        this.logedProdutor = null;
        this.logedGestor = null;
        this.role = null;
    }
  
    login(user: UserModel): Observable<any> {
        return this.http.post<any>(`${this.apiUrl}/login`, user).pipe(
            tap(response => {
                switch (user.role) {
                    case Role.Produtor:
                        // Logic for Produtor
                        this.currentRoleSubject.next(Role.Produtor);
                        this.logedProdutor = response;
                        this.role = Role.Produtor;
                        break;
                    case Role.CoProdutor:
                        // Logic for CoProdutor
                        this.currentRoleSubject.next(Role.CoProdutor);
                        this.logedCoprodutor = response;
                        this.role = Role.CoProdutor;
                        break;
                    case Role.Gestor:
                        // Logic for Gestor
                        this.currentRoleSubject.next(Role.Gestor);
                        this.logedGestor = response;
                        this.role = Role.Gestor;
                        break;
                    default:
                        console.log('Unknown role');
                        break;
                }
            })
        );
    }

    logout() {
        this.logedCoprodutor = null;
        this.logedProdutor = null;
        this.logedGestor = null;
        this.role = null;
    }
}