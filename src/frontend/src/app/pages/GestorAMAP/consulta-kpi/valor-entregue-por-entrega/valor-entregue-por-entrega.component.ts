import { Component, OnInit } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { ProdutorModel } from '../../../../models/produtor.model';
import { MessageService } from 'primeng/api';
import { ProdutorService } from '../../../../services/produtor.service';
import { firstValueFrom } from 'rxjs';
import { EntregaModel } from '../../../../models/entrega.model';
import { SubscricaoService } from '../../../../services/subscricao.service';
import { OfertaService } from '../../../../services/oferta.service';
import { DialogModule } from 'primeng/dialog';
import { EstadoEntregaNamePipe } from '../../../../pipes/estado-entrega.pipe';
import { CoprodutorModel } from '../../../../models/coprodutor.model';
import { CommonModule } from '@angular/common';
import { OfertaModel } from '../../../../models/oferta.model';
import { SubscricaoModel } from '../../../../models/subscricao.model';

export interface CoprodutorEntrega {
  entrega: EntregaModel,
  coprodutor: CoprodutorModel
}

export interface ProdutorEntregas {
  produtor: ProdutorModel,
  // valorTotalEntregue: number,
  entregas: CoprodutorEntrega[]
}

@Component({
  selector: 'valor-entregue-por-entrega',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, EstadoEntregaNamePipe, CommonModule],
  templateUrl: './valor-entregue-por-entrega.component.html',
  styleUrl: './valor-entregue-por-entrega.component.scss'
})

//ValorTotalEntregue is commented until it is proven necessary
export class ValorEntreguePorEntregaComponent implements OnInit {
    produtores!: ProdutorEntregas[];

    valorPorEntregaDialogVisible: boolean = false;
    entregas!: CoprodutorEntrega[];

    constructor(
      private produtorService: ProdutorService,
      private ofertaService: OfertaService,
      private subscricaoService: SubscricaoService,
      private messageService: MessageService
    ) {}

    async ngOnInit(): Promise<void> {
      var produtores = await this.getProdutores();
      this.produtores = await this.getEntregasByProdutor(produtores);
      // this.produtores = this.calculateValorTotalEntregue(produtoresEntregas);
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

    async getEntregasByProdutor(produtores: ProdutorModel[]) : Promise<ProdutorEntregas[]> {
      const produtoresEntregas: ProdutorEntregas[] = [];

      for (const produtor of produtores) {
        let entregas: CoprodutorEntrega[] = [];
        const ofertas = await firstValueFrom(this.ofertaService.getOfertasByProdutorIdAsync(produtor.id));

        for (const oferta of ofertas) {
          const subscricoes = await this.getSubscricoesByOfertaIdAsync(oferta);

          for (const subscricao of subscricoes) {
            for (const entrega of subscricao.entregas) {
              const coprodutorEntrega: CoprodutorEntrega = {
                coprodutor : subscricao.coprodutor,
                entrega : entrega
              }
              entregas.push(coprodutorEntrega);
            }
          }
        }

        const produtorEntrega: ProdutorEntregas = {
          produtor: produtor,
          // valorTotalEntregue: 0,
          entregas: entregas.sort((a, b) => new Date(a.entrega.dataEntrega).getTime() - new Date(b.entrega.dataEntrega).getTime())
        };

        produtoresEntregas.push(produtorEntrega);
      }

      return produtoresEntregas;
    }

    // calculateValorTotalEntregue(produtoresEntregas: ProdutorEntregas[]) : ProdutorEntregas[]{
    //   for(const produtorEntrega of produtoresEntregas) {
    //     var valorTotalEntregue = 0;
    //     for(const entrega of produtorEntrega.entregas) {
    //       for(const produtoQuantidade of entrega.produtosQuantidades) {
    //         valorTotalEntregue += produtoQuantidade.quantidade * produtoQuantidade.produto.preco;
    //       }
    //     }

    //     produtorEntrega.valorTotalEntregue = valorTotalEntregue;
    //   }

    //   return produtoresEntregas;
    // }

    valorPorEntregaDialog(produtor: ProdutorEntregas) {
      this.entregas = produtor.entregas;
      this.valorPorEntregaDialogVisible = true; 
    }

    calculateValorEntreguePorEntrega(entrega: EntregaModel) : number{
      var valorEntregue = 0;

      entrega.produtosQuantidades.forEach(produtoQuantidade => {
        valorEntregue += produtoQuantidade.quantidade * produtoQuantidade.produto.preco;
      });

      return valorEntregue;
    }

    async getSubscricoesByOfertaIdAsync(oferta: OfertaModel) : Promise<SubscricaoModel[]>{
      try {
        return await firstValueFrom(this.subscricaoService.getSubscricoesByOfertaIdAsync(oferta.id));
      } catch (error) {
        return [];
      }
    }
}
