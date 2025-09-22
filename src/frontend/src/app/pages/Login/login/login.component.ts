import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DropdownModule } from 'primeng/dropdown';
import { LoginService } from '../../../services/login.service';
import { MessageService } from 'primeng/api';
import { UserModel } from '../../../models/user.model';
import { Role } from '../../../models/Constant/role.constant';
import { Router } from '@angular/router';
import { AmapService } from '../../../services/amap.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CardModule, ReactiveFormsModule, FormsModule, CommonModule, ButtonModule, DropdownModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  loginForm: FormGroup;
  roles: { name: string, code: string }[];

  constructor(private fb: FormBuilder,
    private loginService: LoginService,
    private messageService: MessageService,
    private router: Router,
    private amapService: AmapService
  ) {
    this.loginForm = this.fb.group({
      username: ['', [Validators.required]],
      password: ['', [Validators.required]],
      role: ['', Validators.required]
    });

    this.roles = [
      { name: 'Produtor', code: '0' },
      { name: 'CoProdutor', code: '1' },
      { name: 'Gestor', code: '2' }
    ];
  }

  onLogin(): void {
    if (this.loginForm.valid) {

      const formValue = this.loginForm.value;
      var role = Role.Produtor;

      switch(formValue.role.name) {
        case "Produtor":
          role = Role.Produtor;
          break;
        case "CoProdutor":
          role = Role.CoProdutor;
          break;
        case "Gestor":
          role = Role.Gestor;
          break;
      }
      
      const userModel: UserModel = {
        id: '',
        username: formValue.username,
        password: formValue.password,
        role: role,
        amapId: this.amapService.amapId
      };

      this.loginService.login(userModel).subscribe({
        next: (response) => {
          this.navigateToDefaultUserPage();
          this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Login com sucesso' });
        },
        error: (error) => {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao fazer login' });
        },
      });
    } else {
    }
  }

  navigateToDefaultUserPage() {
    switch(this.loginService.role) {
      case Role.Produtor:
        this.navigateTo('catalogo');
        break;
      case Role.CoProdutor:
        this.navigateTo('ofertas');
        break;
      case Role.Gestor:
        this.navigateTo('periodos');
        break;
    }
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
