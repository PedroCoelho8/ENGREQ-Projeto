import { Component } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { OfertaModel } from '../../../models/oferta.model';
import { OfertaService } from '../../../services/oferta.service';
import { MessageService } from 'primeng/api';
import { SubscricaoProdutoComponent } from '../subscricao-produto/subscricao-produto.component';
import { DialogModule } from 'primeng/dialog';
import { ProdutoModel } from '../../../models/produto.model';
import { Router } from '@angular/router';
import { TipoOfertaNamePipe } from '../../../pipes/tipo-oferta.pipe';
import { TipoOferta } from '../../../models/Constant/tipoOferta.constant';
import { AmapService } from '../../../services/amap.service';

interface DataEntregaProdutos {
  dataEntrega: string,
  produtos: ProdutoModel[]
}

@Component({
  selector: 'app-ofertas',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, TipoOfertaNamePipe],
  templateUrl: './ofertas.component.html',
  styleUrl: './ofertas.component.scss'
})
export class OfertasComponent {
  ofertas!: OfertaModel[];

  entregaDialogVisible: boolean = false;
  entregas!: DataEntregaProdutos[];
  selectedOferta!: OfertaModel;

  produtoDialogVisible: boolean = false;
  produtos!: ProdutoModel[];

  constructor(
    private ofertaService: OfertaService,
    private messageService: MessageService,
    private router: Router,
    private amapService: AmapService
  ) {}

  ngOnInit() {
    this.ofertaService.getOfertas(this.amapService.amapId).subscribe({
      next: (data) => {
        this.ofertas = data
      },
      error: (error) => {
        if(error.status === 404) {
          this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem ofertas de momento' });
        } else {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar ofertas' });
        }
      },
    });
  }

  getDatasEntrega(oferta: OfertaModel): string {
    if(oferta.cabazes?.length == 0) {
      return this.joinListItems(oferta.produtos, 'dataEntrega');
    } else {
      return this.joinListItems(oferta.cabazes, 'dataEntrega');
    }
  }

  joinListItems<T>(list: T[], propertyKey?: keyof T): string {
    if (!list || list.length === 0) {
      return '';
    }

    if (propertyKey) {
        return Array.from(
            new Set(
                list
                    .map(item => item[propertyKey])
                    .filter(value => value !== undefined && value !== null)
            )
        ).join(', ');
    }

    return Array.from(new Set(list)).join(', ');
  }

  navigateToSubscricao(oferta: OfertaModel) {
    if(oferta.tipoOferta == TipoOferta.Produtos) {
      this.navigateTo('subscricao-produto',oferta.id);
    } else {
      this.navigateTo('subscricao-cabaz', oferta.id);
    }
  }

  navigateTo(route: string, params: any): void {
    this.router.navigate([route, params]);
  }

  openEntregaDialog(oferta: OfertaModel) {
    var datasEntrega = this.getDatasEntrega(oferta).split(',').map(date => date.trim());
    const entregas : DataEntregaProdutos[] = [];

    if(oferta.tipoOferta == TipoOferta.Produtos) {
      for(const dataEntrega of datasEntrega) {
        const produtos :  ProdutoModel[] = [];
        for(const produto of oferta.produtos) {
          if(produto.dataEntrega == dataEntrega) {
            produtos.push(produto.produto);
          }
        }
        const entrega : DataEntregaProdutos = {
          dataEntrega: dataEntrega,
          produtos: produtos
        }
        entregas.push(entrega);
      }
      this.entregas = entregas;
      this.entregaDialogVisible = true;
    } else {
      //Open produtoDialog directly
      this.produtos = oferta.cabazes[0].cabaz.produtos;
      this.produtoDialogVisible = true;
    }

    this.selectedOferta = oferta;
  }

  openProdutoDialog(entrega: DataEntregaProdutos) {
    const produtos: ProdutoModel[] = []

    for(const produto of entrega.produtos) {
      produtos.push(produto);
    }

    this.produtos = produtos;
    this.produtoDialogVisible = true;
  }
}
