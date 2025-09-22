import { Component, OnInit } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { EntregaModel } from '../../../models/entrega.model';
import { EntregaService } from '../../../services/entrega.service';
import { MessageService } from 'primeng/api';
import { ProdutoQuantidade } from '../../../models/produto-quantidade.model';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-entregas',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, InputNumberModule, FormsModule],
  templateUrl: './entregas.component.html',
  styleUrl: './entregas.component.scss'
})
export class EntregasComponent implements OnInit {

  entregas!: EntregaModel[];

  detalhesEntregaDialogVisible: boolean = false;
  produtosQuantidades!: ProdutoQuantidade[];
  selectedEntrega!: EntregaModel;

  updateQuantiadeDialogVisible: boolean = false;
  produtosQuantidadesUpdate!: ProdutoQuantidade[];

  constructor(
    private entregaService: EntregaService,
    private messageService: MessageService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.refreshEntregas();
  }

  refreshEntregas() {
    this.entregaService.getEntregas().subscribe({
      next: (data) => {
        this.entregas = data
      },
      error: (error) => {
        if(error.status === 404) {
          this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem entregas de momento' });
        } else {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar Entregas' });
        }
      },
    });
  }

  navigateTo(route: string, params: any): void {
    this.router.navigate([route, params]);
  }
}
