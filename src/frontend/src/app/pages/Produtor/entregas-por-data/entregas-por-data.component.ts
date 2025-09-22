import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { EntregaService } from '../../../services/entrega.service';
import { EntregaModel } from '../../../models/entrega.model';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { SubscricaoService } from '../../../services/subscricao.service';
import { ProdutoQuantidade } from '../../../models/produto-quantidade.model';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { FormsModule } from '@angular/forms';
import { SubscricaoModel } from '../../../models/subscricao.model';

export interface EntregaSubscricaoModel {
    entrega: EntregaModel,
    subscricao: SubscricaoModel
}

@Component({
  selector: 'app-entregas-por-data',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, InputNumberModule, FormsModule],
  templateUrl: './entregas-por-data.component.html',
  styleUrl: './entregas-por-data.component.scss'
})

export class EntregasPorDataComponent implements OnInit {
  
  data!: string | null;
  subscricaoEntregas : EntregaSubscricaoModel[] = [];

  //Detalhes Entrega Dialog
  detalhesEntregaDialogVisible: boolean = false;
  produtosQuantidades!: ProdutoQuantidade[];
  selectedEntrega!: EntregaModel;

  //Update Produtos Quantidades Dialog
  updateQuantidadeDialogVisible: boolean = false;
  produtosQuantidadesUpdate!: ProdutoQuantidade[];

  constructor(
      private messageService: MessageService,
      private route: ActivatedRoute,
      private router: Router,
      private entregaService: EntregaService,
      private subscricaoService: SubscricaoService
    ){}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.data = params.get('data');
      this.entregaService.getEntregasByData(this.data).subscribe({
        next: (data) => {
          this.setSubscricaoEntregaDictionary(data);
        },
        error: (error) => {
          if(error.status === 404) {
            this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem entregas para a data selecionada de momento' });
          } else {
            this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar entregas' });
          }
        },
        });
    });
  }

  setSubscricaoEntregaDictionary(entregas : EntregaModel[]) {
    entregas.forEach(entrega => {
      this.subscricaoService.getSubscricaoByIdAsync(entrega.subscricaoId).subscribe({
        next: (data) => {
          const entregaSubscricao: EntregaSubscricaoModel = {
            entrega: entrega,
            subscricao: data
          };

          this.subscricaoEntregas.push(entregaSubscricao);
        },
        error: (error) => {
          if(error.status === 404) {
            this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem entregas para a data selecionada de momento' });
          } else {
            this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar entregas' });
          }
        },
        });
    });
  }

  openDetalhesEntregaDialog(entrega: EntregaModel) {
    this.selectedEntrega = entrega;
    this.produtosQuantidades = entrega.produtosQuantidades;
    this.detalhesEntregaDialogVisible = true;
  }

  openUpdateQuantidadeDialog(produtoQuantidade: ProdutoQuantidade) {
      this.produtosQuantidadesUpdate = [];
      this.produtosQuantidadesUpdate.push(produtoQuantidade);
  
      this.updateQuantidadeDialogVisible = true;
  }

  updateEntrega() {
    this.entregaService.updateProdutosQuantidadesEntrega(this.selectedEntrega).subscribe({
      next: () => {
        this.detalhesEntregaDialogVisible = false;
        this.navigateTo('entregas');
        this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Entrega atualizada com sucesso' });
      },
      error: () => {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao atualizar entrega' });
      },
    });
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
