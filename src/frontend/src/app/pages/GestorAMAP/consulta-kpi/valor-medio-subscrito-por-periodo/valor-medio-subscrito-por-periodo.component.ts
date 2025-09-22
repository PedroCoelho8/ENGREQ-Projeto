import { Component } from '@angular/core';
import { CoprodutorModel } from '../../../../models/coprodutor.model';
import { SubscriptionPeriodModel } from '../../../../models/subscription-period.model';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { CoprodutorService } from '../../../../services/coprodutor.service';
import { SubscriptionPeriodService } from '../../../../services/subscription-period.service';
import { SubscricaoService } from '../../../../services/subscricao.service';
import { MessageService } from 'primeng/api';
import { firstValueFrom } from 'rxjs';
import { EntregaModel } from '../../../../models/entrega.model';
import { SubscricaoModel } from '../../../../models/subscricao.model';
import { UntypedFormBuilder } from '@angular/forms';
import { AmapService } from '../../../../services/amap.service';

export interface ValorSubscritoPeriodo {
  valorSubscrito: number,
  periodo: SubscriptionPeriodModel
}

export interface CoProdutorPeriodos {
  coprodutor: CoprodutorModel,
  periodos: ValorSubscritoPeriodo[],
  valorMedioSubscrito: number
}

@Component({
  selector: 'valor-medio-subscrito-por-periodo',
  standalone: true,
  imports: [TableModule, DialogModule, ButtonModule],
  templateUrl: './valor-medio-subscrito-por-periodo.component.html',
  styleUrl: './valor-medio-subscrito-por-periodo.component.scss'
})
export class ValorMedioSubscritoPorPeriodoComponent {
  coprodutores!: CoProdutorPeriodos[];

  periodos!: ValorSubscritoPeriodo[];
  valorPorPeriodoDialogVisible: boolean = false;
  
  constructor(
      private coprodutorService: CoprodutorService,
      private periodoSubscricaoService: SubscriptionPeriodService,
      private subscricaoService: SubscricaoService,
      private messageService: MessageService,
      private amapService: AmapService
  ) {}

  async ngOnInit(): Promise<void> {
    var coprodutores = await this.getCoProdutores();
    var periodos = await this.getPeriodosSubscricao();
    this.coprodutores = await this.getCoprodutoresValorMedioSubscrito(coprodutores, periodos);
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

  async getCoprodutoresValorMedioSubscrito(coProdutores: CoprodutorModel[], periodos: SubscriptionPeriodModel[]) : Promise<CoProdutorPeriodos[]> {
      const coprodutoresValorMedioSubscrito : CoProdutorPeriodos[] = [];
      
      for(const coprodutor of coProdutores) {
        var subscricoes = await this.getSubscricoesByCoprodutor(coprodutor.id);
        var valoresSubscritosPeriodo : ValorSubscritoPeriodo[] = [];
        for(const periodo of periodos) {
          var valorSubscrito = 0;
          for(const subscricao of subscricoes) {
            if(subscricao.subscriptionPeriodId == periodo.id) {
              for(const subscricao of subscricoes) {
                for(const entrega of subscricao.entregas) {
                  for(const pq of entrega.produtosQuantidades) {
                    valorSubscrito += pq.produto.preco * pq.quantidade;
                  }
                }
              }
            }
          }

          const valorSubscritoPeriodo : ValorSubscritoPeriodo = {
            periodo : periodo,
            valorSubscrito: valorSubscrito
          }
          valoresSubscritosPeriodo.push(valorSubscritoPeriodo);
        }

        const coprodutorValorMedioSubscrito : CoProdutorPeriodos = {
          coprodutor : coprodutor,
          periodos : valoresSubscritosPeriodo,
          valorMedioSubscrito : this.getMediaValorSubscrito(valoresSubscritosPeriodo)
        }

        coprodutoresValorMedioSubscrito.push(coprodutorValorMedioSubscrito);
      }
  
      return coprodutoresValorMedioSubscrito;
    }

    getMediaValorSubscrito(valoresSubscritosPeriodo: ValorSubscritoPeriodo[]) : number{
      var valorMedioSubscrito = 0;
      var numeroPeriodos = 0;

      for(const valorSubscrito of valoresSubscritosPeriodo) {
        valorMedioSubscrito += valorSubscrito.valorSubscrito;
        if(valorSubscrito.valorSubscrito > 0) {
          numeroPeriodos += 1;
        }
      }

      if(valorMedioSubscrito == 0) {
        return 0;
      }

      return valorMedioSubscrito / numeroPeriodos;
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

    openValorPeriodoDialog(coprodutor: CoProdutorPeriodos) {
      this.periodos = coprodutor.periodos;
      this.valorPorPeriodoDialogVisible = true;
    }
}
