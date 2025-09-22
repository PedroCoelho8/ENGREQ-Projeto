import { Component } from '@angular/core';
import { MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { SubscricaoService } from '../../../services/subscricao.service';
import { SubscricaoModel } from '../../../models/subscricao.model';
import { EstadoSubscricaoNamePipe } from '../../../pipes/estado-subscricao.pipe';
import { FormaPagamentoNamePipe } from '../../../pipes/forma-pagamento.pipe';
import { FormaFracionamentoNamePipe } from '../../../pipes/forma-fracionamento.pipe';
import { DialogModule } from 'primeng/dialog';
import { PagamentoModel } from '../../../models/pagamento.model';
import { EstadoPagamentosNamePipe } from '../../../pipes/estado-pagamento.pipe';
import { EntregaModel } from '../../../models/entrega.model';
import { ProdutoQuantidade } from '../../../models/produto-quantidade.model';
import { LoginService } from '../../../services/login.service';

@Component({
  selector: 'app-subscricoes',
  standalone: true,
  imports: [
    TableModule, ButtonModule, EstadoSubscricaoNamePipe,
    FormaPagamentoNamePipe, FormaFracionamentoNamePipe, DialogModule,
    EstadoPagamentosNamePipe
  ],
  templateUrl: './subscricoes.component.html',
  styleUrl: './subscricoes.component.scss'
})
export class SubscricoesComponent {
  subscricoes!: SubscricaoModel[];
  
  pagamentosDialogVisible: boolean = false;
  pagamentos!: PagamentoModel[];

  entregasDialogVisible: boolean = false;
  entregas!: EntregaModel[];
  precoTotal: number;

  produtosQuantidadesDialogVisible: boolean = false;
  produtosQuantidades!: ProdutoQuantidade[];

  constructor(
    private subscricaoService: SubscricaoService,
    private messageService: MessageService,
    private loginService: LoginService
  ) {
    this.precoTotal = 0;
  }

  ngOnInit() {
    this.refreshSubscricoes();
  }

  openPagamentosDialog(pagamentos: PagamentoModel[]) {
    this.pagamentos = pagamentos;
    this.pagamentosDialogVisible = true;
  }

  openEntregasDialog(entregas: EntregaModel[]) {
    this.precoTotal = 0;

    this.entregas = entregas.sort((a, b) => {
      const dateA = new Date(a.dataEntrega).getTime();
      const dateB = new Date(b.dataEntrega).getTime();
      return dateA - dateB;
    });

    this.entregas.forEach(entrega => {
      entrega.produtosQuantidades.forEach(produtoQuantidade => {
        this.precoTotal += produtoQuantidade.produto.preco * produtoQuantidade.quantidade;
      });
    })

    this.entregasDialogVisible = true;
  }

  openProdutosQuantidadesDialog(entrega: EntregaModel) {
    this.produtosQuantidades = entrega.produtosQuantidades;
    this.produtosQuantidadesDialogVisible = true;
  }

  calculatePrecoTotalPorEntrega(entrega: EntregaModel) : number {
    let precoTotal = 0;

    entrega.produtosQuantidades.forEach(pq => {
      precoTotal += pq.produto.preco * pq.quantidade;
    })

    return precoTotal;
  }

  refreshSubscricoes() {
    this.subscricaoService.getSubscricoesByCoprodutorIdAsync(this.loginService.logedCoprodutor!.id).subscribe({
      next: (data) => {
        this.subscricoes = data
      },
      error: (error) => {
        if(error.status === 404) {
          this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem subscrições de momento' });
        } else {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar subscrições' });
        }
      },
    });
  }
}
