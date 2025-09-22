import { Component } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { TableModule } from 'primeng/table';
import { EstadoEntregaNamePipe } from '../../../../pipes/estado-entrega.pipe';
import { CommonModule } from '@angular/common';
import { ProdutorModel } from '../../../../models/produtor.model';
import { SubscriptionPeriodModel } from '../../../../models/subscription-period.model';
import { ProdutorService } from '../../../../services/produtor.service';
import { OfertaService } from '../../../../services/oferta.service';
import { SubscricaoService } from '../../../../services/subscricao.service';
import { MessageService } from 'primeng/api';
import { firstValueFrom } from 'rxjs';
import { OfertaModel } from '../../../../models/oferta.model';
import { SubscricaoModel } from '../../../../models/subscricao.model';
import { SubscriptionPeriodService } from '../../../../services/subscription-period.service';
import { AmapService } from '../../../../services/amap.service';

export interface ValorEntreguePeriodo {
  valorEntregue: number,
  periodo: SubscriptionPeriodModel
}

export interface ProdutorPeriodos {
  produtor: ProdutorModel,
  periodos: ValorEntreguePeriodo[]
}

@Component({
  selector: 'valor-entregue-por-periodo',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, EstadoEntregaNamePipe, CommonModule],
  templateUrl: './valor-entregue-por-periodo.component.html',
  styleUrl: './valor-entregue-por-periodo.component.scss'
})
export class ValorEntreguePorPeriodoComponent {
  produtores!: ProdutorPeriodos[];
  
  valorPorEntregaDialogVisible: boolean = false;
  periodos!: ValorEntreguePeriodo[];

  constructor(
    private produtorService: ProdutorService,
    private periodoSubscricaoService: SubscriptionPeriodService,
    private ofertaService: OfertaService,
    private subscricaoService: SubscricaoService,
    private messageService: MessageService,
    private amapService: AmapService
  ) {}

  async ngOnInit(): Promise<void> {
    var produtores = await this.getProdutores();
    var periodos = await this.getPeriodosSubscricao();
    this.produtores = await this.getValorEntregueByPeriodo(produtores, periodos);
  }

  async getProdutores(): Promise<ProdutorModel[]> {
    try {
      return await firstValueFrom(this.produtorService.getProdutores());
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem produtores de momento' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar Produtores' });
      }
      return [];
    }
  }

  async getPeriodosSubscricao(): Promise<SubscriptionPeriodModel[]> {
    try {
      return await firstValueFrom(this.periodoSubscricaoService.getSubscriptionPeriods(this.amapService.amapId));
      return [];
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem periodos de subscricao' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar periodos de subscrição' });
      }
      return [];
    }
  }

  async getValorEntregueByPeriodo(produtores: ProdutorModel[], periodos: SubscriptionPeriodModel[]) : Promise<ProdutorPeriodos[]> {
    const produtoresPeriodos: ProdutorPeriodos[] = [];

    for (const produtor of produtores) {
      let valoresEntreguesPeriodo: ValorEntreguePeriodo[] = [];

      for (const periodo of periodos) {
        const ofertas = await this.getOfertasByProdutorIdAndPeriodoAsync(produtor, periodo);
        var valorTotalEntregue = 0;
        for (const oferta of ofertas) {
          const subscricoes = await this.getSubscricoesByOfertaIdAsync(oferta);
          for (const subscricao of subscricoes) {
            for (const entrega of subscricao.entregas) {
              if(entrega.estadoEntrega == 1) {
                for (const produtoQuantidade of entrega.produtosQuantidades) {
                  valorTotalEntregue += produtoQuantidade.quantidade * produtoQuantidade.produto.preco;
                }
              }
            }
          }
        }

        const valorEntreguePeriodo: ValorEntreguePeriodo = {
          valorEntregue : valorTotalEntregue,
          periodo : periodo
        };

        valoresEntreguesPeriodo.push(valorEntreguePeriodo);
      }

      const produtorPeriodos: ProdutorPeriodos = {
        produtor: produtor,
        periodos: valoresEntreguesPeriodo
      };

      produtoresPeriodos.push(produtorPeriodos);
    }

    return produtoresPeriodos;
  }

  async getSubscricoesByOfertaIdAsync(oferta: OfertaModel) : Promise<SubscricaoModel[]>{
    try {
      return await firstValueFrom(this.subscricaoService.getSubscricoesByOfertaIdAsync(oferta.id));
    } catch (error) {
      return [];
    }
  }

  async getOfertasByProdutorIdAndPeriodoAsync(produtor: ProdutorModel, periodo: SubscriptionPeriodModel) : Promise<OfertaModel[]>{
    try {
      return await firstValueFrom(this.ofertaService.getOfertasByProdutorIdAndPeriodoAsync(produtor.id, periodo.id));
    } catch (error) {
      return [];
    }
  }

  valorPorEntregaDialog(produtor: ProdutorPeriodos) {
    this.periodos = produtor.periodos;
    this.valorPorEntregaDialogVisible = true; 
  }
}
