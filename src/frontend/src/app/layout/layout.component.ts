import { AfterViewInit, Component, OnInit } from '@angular/core';
import { SidebarModule } from 'primeng/sidebar';
import { ButtonModule } from 'primeng/button';
import { ToolbarModule } from 'primeng/toolbar';
import { Router } from '@angular/router';
import { LoginService } from '../services/login.service';
import { Role } from '../models/Constant/role.constant';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [SidebarModule, ButtonModule, ToolbarModule, CommonModule],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss'
})
export class LayoutComponent implements OnInit {
  sidebarVisible: boolean = false;

  userRole!: Role | null;

  constructor(private router: Router,
    private loginService: LoginService
  ) {}

  ngOnInit(): void {
    this.loginService.currentRole$.subscribe(role => {
      this.userRole = role;
    });
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }

  evaluateRole(roles: string) : boolean {

    var rolesArray = roles.split(',');

    for(const role of rolesArray) {
      switch(role) {
        case "Produtor":
          if(this.userRole == Role.Produtor) 
            return true;
          break;
        case "CoProdutor":
          if(this.userRole == Role.CoProdutor)
            return true;
          break;
        case "Gestor":
          if(this.userRole == Role.Gestor)
            return true;
          break;
      }
    }

    return false;
  }

  terminarSessao() {
    this.loginService.logout();
    this.navigateTo('amap');
  }
}
