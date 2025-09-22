import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-criar-oferta',
  standalone: true,
  imports: [ButtonModule],
  templateUrl: './criar-oferta.component.html',
  styleUrl: './criar-oferta.component.scss'
})
export class CriarOfertaComponent {

  constructor(private router: Router) {}

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
