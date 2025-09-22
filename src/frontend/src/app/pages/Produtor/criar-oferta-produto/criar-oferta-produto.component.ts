import { Component } from '@angular/core';
import { OfertaService } from '../../../services/oferta.service';
import { MessageService } from 'primeng/api';
import { SubscriptionPeriodService } from '../../../services/subscription-period.service';
import { SubscriptionPeriodModel } from '../../../models/subscription-period.model';
import { firstValueFrom } from 'rxjs';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { ProdutoModel } from '../../../models/produto.model';
import { DialogModule } from 'primeng/dialog';
import { ProdutorService } from '../../../services/produtor.service';
import { CatalogoModel } from '../../../models/catalogo.model';
import { FormsModule } from '@angular/forms';
import { CheckboxModule } from 'primeng/checkbox';
import { CommonModule } from '@angular/common';
import { CreateOfertaDto } from '../../../models/Dto/createOferta.dto';
import { CreateProdutoOfertaDto } from '../../../models/Dto/createProdutoOferta.dto';
import { FormaFracionamento } from '../../../models/Constant/formaFracionamento.constant';
import { FormaPagamento } from '../../../models/Constant/formaPagamento.constant';
import { Router } from '@angular/router';
import { TipoOferta } from '../../../models/Constant/tipoOferta.constant';
import { LoginService } from '../../../services/login.service';
import { AmapService } from '../../../services/amap.service';

interface DataEntregaProdutos {
  dataEntrega: string,
  produtos: ProdutoModel[]
}

@Component({
  selector: 'app-criar-oferta-produto',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, FormsModule, CheckboxModule, CommonModule],
  templateUrl: './criar-oferta-produto.component.html',
  styleUrl: './criar-oferta-produto.component.scss'
})
export class CriarOfertaProdutoComponent {
  periodoSubscricaoId!: string;
  entregas!: DataEntregaProdutos[];
  selectedEntregas: DataEntregaProdutos[] = [];
  
  produtoDialogVisible: boolean = false;
  selectedEntrega!: DataEntregaProdutos;
  produtos!: ProdutoModel[];
  selectedProdutos: ProdutoModel[] = [];

  selectedFormasPagamento: any[] = [];
  formasPagamento: any[] = [
      { name: 'Dinheiro', key: '0' },
      { name: 'Transferencia', key: '1' },
      { name: 'Mbway', key: '2' }
  ];

  selectedFormasFracionamento: any[] = [];
  formasFracionamento: any[] = [
      { name: 'Mensal', key: '0' },
      { name: 'Trimestral', key: '1' }
  ];

  constructor(
    private periodoSubscricaoService: SubscriptionPeriodService,
    private produtorService: ProdutorService,
    private ofertaService: OfertaService,
    private messageService: MessageService,
    private router: Router,
    private loginService: LoginService,
    private amapService: AmapService
  ) {}

  async ngOnInit() {
    var periodoSubscricao = await this.getCurrentSubscriptionPeriod();
    var catalogo = await this.getCatalogo();

    if(periodoSubscricao != undefined && catalogo != undefined) {
      this.periodoSubscricaoId = periodoSubscricao.id;
      this.entregas = this.getDataEntregaProducts(catalogo, periodoSubscricao?.deliveryDates);
    }
  }

  createOferta() {
      if(!this.validateOferta()) {
        return;
      }

      const createProdutosOfertaDto : CreateProdutoOfertaDto[] = []

      for(const entrega of this.selectedEntregas) {
        for(const produto of entrega.produtos) {
          if(this.selectedProdutos.includes(produto)) {
            const produtoOfertaDto : CreateProdutoOfertaDto = {
              produtoId : produto.id,
              dataEntrega : entrega.dataEntrega
            }

            createProdutosOfertaDto.push(produtoOfertaDto);
          }
        }
      }

      const createOfertaDto: CreateOfertaDto = {
        produtorId: this.loginService.logedProdutor!.id,
        produtos: createProdutosOfertaDto,
        cabazes : [], //Handled in a different page
        formasPagamento: this.selectedFormasPagamento.map(item => FormaPagamento[item.name as keyof typeof FormaPagamento]),
        formasFracionamento: this.selectedFormasFracionamento.map(item => FormaFracionamento[item.name as keyof typeof FormaFracionamento]),
        periodoSubscricaoId: this.periodoSubscricaoId,
        tipoOferta: TipoOferta.Produtos,
        amapId: this.amapService.amapId
      };

      this.ofertaService.createOferta(createOfertaDto).subscribe({
        next: (response) => {
          this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Oferta criada com sucesso' });
          this.router.navigate(['ofertas']);
        },
        error: (error) => {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar oferta' });
        },
      });
  }

  validateOferta() : boolean {
    if(this.selectedEntregas.length == 0) {
      this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'Oferta tem que ter pelo menos uma data de entrega selecionada' })
      return false;
    }

    for(const entrega of this.selectedEntregas) {
      if(!entrega.produtos.some(item => this.selectedProdutos.includes(item))) {
        this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'As entregas selecionadas têm que ter pelo menos 1 produto selecionado' })
        return false;
      }
    }

    if(this.selectedFormasPagamento.length == 0) {
      this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'Oferta tem que ter pelo menos uma forma de pagamento selecionada' })
      return false;
    }

    if(this.selectedFormasFracionamento.length == 0) {
      this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'Oferta tem que ter pelo menos uma forma de fracionamento selecionada' })
      return false;
    }

    return true;
  }

  getDataEntregaProducts(catalogo: CatalogoModel, datasEntrega: string[]) : DataEntregaProdutos[] {
    const produtos : DataEntregaProdutos[] = [];
    
    for(const dataEntrega of datasEntrega) {
      var dataEntregaProdutos : DataEntregaProdutos = {
        dataEntrega : dataEntrega,
        produtos : catalogo.produtos.map(produto => JSON.parse(JSON.stringify(produto)))
      }

      produtos.push(dataEntregaProdutos);
    }
    return produtos;
  }

  async getCurrentSubscriptionPeriod(): Promise<SubscriptionPeriodModel | undefined> {
    try {
      return await firstValueFrom(this.periodoSubscricaoService.getCurrentSubscriptionPeriod(this.amapService.amapId));
      return undefined;
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existe um periodo de subscrição ativo de momento' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar periodo de subscrição' });
      }
      return undefined;
    }
  }

  async getCatalogo(): Promise<CatalogoModel | undefined> {
    try {
      return await firstValueFrom(this.produtorService.getCatalogo('db67b1e6-6c5d-4d84-a4ea-9fb5c4e34ad6'));
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existe catalogo para este produtor' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar catalogo de produtor' });
      }
      return undefined;
    }
  }

  openProdutoDialog(entrega: DataEntregaProdutos) {
    this.produtos = entrega.produtos;
    this.produtoDialogVisible = true;
  }
}