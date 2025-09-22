import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { CoprodutorModel } from '../../../../models/coprodutor.model';
import { CoprodutorService } from '../../../../services/coprodutor.service';
import { SubscriptionPeriodService } from '../../../../services/subscription-period.service';
import { SubscricaoService } from '../../../../services/subscricao.service';
import { MessageService } from 'primeng/api';
import { firstValueFrom } from 'rxjs';
import { SubscricaoModel } from '../../../../models/subscricao.model';
import { EntregaModel } from '../../../../models/entrega.model';
import { DialogModule } from 'primeng/dialog';

interface CoprodutorValorMedioSubscrito{
  coprodutor: CoprodutorModel,
  entregas: EntregaModel[],
  valorMedioSubscrito: number
}

@Component({
  selector: 'valor-medio-subscrito-por-entrega',
  standalone: true,
  imports: [TableModule, DialogModule, ButtonModule, CommonModule],
  templateUrl: './valor-medio-subscrito-por-entrega.component.html',
  styleUrl: './valor-medio-subscrito-por-entrega.component.scss'
})
export class ValorMedioSubscritoPorEntregaComponent {

  coprodutores!: CoprodutorValorMedioSubscrito[];

  entregas!: EntregaModel[];
  entregasDialogVisible: boolean = false;

  constructor(
      private coprodutorService: CoprodutorService,
      private subscricaoService: SubscricaoService,
      private messageService: MessageService
  ) {}

  async ngOnInit(): Promise<void> {
    var coProdutores = await this.getCoProdutores();
    this.coprodutores = await this.getCoprodutoresValorMedioSubscrito(coProdutores);
  }
  
  async getCoProdutores(): Promise<CoprodutorModel[]> {
    try {
      return await firstValueFrom(this.coprodutorService.getCoprodutores());
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem co-produtores de momento' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar co-produtores' });
      }
      return [];
    }
  }

  async getCoprodutoresValorMedioSubscrito(coProdutores: CoprodutorModel[]) : Promise<CoprodutorValorMedioSubscrito[]> {
    const coprodutoresValorMedioSubscrito : CoprodutorValorMedioSubscrito[] = [];
    
    for(const coprodutor of coProdutores) {
      var subscricoes = await this.getSubscricoesByCoprodutor(coprodutor.id);
      var valorPorEntrega: number[] = [];
      var entregas: EntregaModel[] = [];
      for(const subscricao of subscricoes) {
        for(const entrega of subscricao.entregas) {
          var valorEntrega = 0;
          for(const pq of entrega.produtosQuantidades) {
            valorEntrega += pq.produto.preco * pq.quantidade;
          }
          valorPorEntrega.push(valorEntrega);
          entregas.push(entrega);
        }
      }

      const coprodutorValorMedioSubscrito : CoprodutorValorMedioSubscrito = {
        coprodutor : coprodutor,
        entregas: entregas,
        valorMedioSubscrito : this.getMediaValorEntregas(valorPorEntrega)
      }
      
      coprodutoresValorMedioSubscrito.push(coprodutorValorMedioSubscrito);
    }

    return coprodutoresValorMedioSubscrito;
  }

  async getSubscricoesByCoprodutor(coprodutorId: string): Promise<SubscricaoModel[]> {
    try {
      return await firstValueFrom(this.subscricaoService.getSubscricoesByCoprodutorIdAsync(coprodutorId));
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem subscricoes de momento' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar subscricoes' });
      }
      return [];
    }
  }

  getMediaValorEntregas(valorPorEntrega: number[]) : number {
    var valorTotal = valorPorEntrega.reduce((total, num) => total + num, 0);

    if(valorTotal == 0) {
      return 0;
    }

    return valorTotal / valorPorEntrega.length;
  }

  openEntregasDialog(coprodutor: CoprodutorValorMedioSubscrito) {
    this.entregas = coprodutor.entregas;
    this.entregasDialogVisible = true;
  }

  getValorTotalEntrega(entrega: EntregaModel) : number {
    var valorTotalEntrega = 0;
    for(const pq of entrega.produtosQuantidades) {
      valorTotalEntrega += pq.produto.preco * pq.quantidade;
    }

    return valorTotalEntrega;
  }
}
