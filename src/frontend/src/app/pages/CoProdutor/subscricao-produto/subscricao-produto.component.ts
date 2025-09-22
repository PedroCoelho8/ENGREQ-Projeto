import { Component, OnInit} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { TableModule } from 'primeng/table';
import { InputNumberModule } from 'primeng/inputnumber';
import { ButtonModule } from 'primeng/button';
import { FormaPagamento } from '../../../models/Constant/formaPagamento.constant';
import { FormaFracionamento } from '../../../models/Constant/formaFracionamento.constant';
import { OfertaModel } from '../../../models/oferta.model';
import { MultiSelectModule } from 'primeng/multiselect';
import { CreateEntregaDto } from '../../../models/Dto/createEntrega.dto';
import { SubscricaoService } from '../../../services/subscricao.service';
import { MessageService } from 'primeng/api';
import { ProdutoQuantidade } from '../../../models/produto-quantidade.model';
import { ActivatedRoute, Router } from '@angular/router';
import { OfertaService } from '../../../services/oferta.service';
import { NgFor, NgIf } from '@angular/common';
import { DialogModule } from 'primeng/dialog';
import { CreateSubscricaoDto } from '../../../models/Dto/createSubscricao.dto';
import { TipoOferta } from '../../../models/Constant/tipoOferta.constant';
import { LoginService } from '../../../services/login.service';
import { AmapService } from '../../../services/amap.service';

@Component({
  selector: 'app-subscricao-produto',
  standalone: true,
  imports: [FormsModule, DropdownModule, TableModule,
  InputNumberModule, ButtonModule, MultiSelectModule,
  NgIf, NgFor, DialogModule],
  templateUrl: './subscricao-produto.component.html',
  styleUrl: './subscricao-produto.component.scss',
})
export class SubscricaoProdutoComponent implements OnInit {
  oferta!: OfertaModel;
  entregas!: CreateEntregaDto[];
  selectedEntregas!: CreateEntregaDto[];
  produtosQuantidades!: ProdutoQuantidade[];

  precoTotal: number = 0;

  formasPagamento!: string[];
  formasFracionamento!: string[];
  selectedFormaPagamento!: string;
  selectedFormaFracionamento!: string;

  produtoQuantidadeDialogVisible: boolean = false;

  constructor(
    private subscricaoService: SubscricaoService,
    private ofertaService: OfertaService,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private router: Router,
    private loginService: LoginService,
    private amapService: AmapService
  ){}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      this.ofertaService.getOfertaByIdAsync(id).subscribe({
        next: (data) => {
          this.oferta = data
          console.log(data);
          this.entregas = this.createEntregas(this.oferta);
          this.formasFracionamento = this.GetFormasFracionamentoValues(this.oferta.formasFracionamento);
          this.formasPagamento = this.GetFormasPagamentoValues(this.oferta.formasPagamento);
        },
        error: (error) => {
          console.error('Error fetching ofertas:', error);
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar ofertas' });
        },
        });
    });
  }

  createEntregas(oferta: OfertaModel): CreateEntregaDto[] {
    const entregas: CreateEntregaDto[] = [];
  
    var datasEntrega = this.getDatasEntrega(oferta).split(',').map(date => date.trim());
    datasEntrega.forEach((dataEntrega) => {
      const produtosQuantidades = this.createProdutosQuantidades(oferta, dataEntrega).map((pq) => ({
        ...pq,
        dataEntrega,
      }));
  
      const entrega: CreateEntregaDto = {
        dataEntrega : dataEntrega,
        produtosQuantidades : produtosQuantidades,
      };
  
      entregas.push(entrega);
    });
  
    return entregas;
  }

  getDatasEntrega(oferta: OfertaModel): string {
    if(oferta.tipoOferta == TipoOferta.Produtos) {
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

  createProdutosQuantidades(oferta: OfertaModel, dataEntrega: string): ProdutoQuantidade[] {
    const produtosQuantidades : ProdutoQuantidade [] = [];
    
    if(oferta.tipoOferta == TipoOferta.Produtos) {
      for(const produto of oferta.produtos) {
        if(produto.dataEntrega === dataEntrega) {
          const produtoQuantidade : ProdutoQuantidade = {
            produtoId: produto.produto.id,
            produto: {
              id: produto.produto.id,
              nome: produto.produto.nome,
              descricao: produto.produto.descricao,
              preco: produto.produto.preco,
              unidadeMedida: produto.produto.unidadeMedida,
            },
            quantidade: 0,
            dataEntrega: null,
            subscricaoId: null,
          }
          produtosQuantidades.push(produtoQuantidade);
        }
      }
    } else {
      for(const produto of oferta.cabazes[0].cabaz.produtos) {
        const produtoQuantidade : ProdutoQuantidade = {
          produtoId: produto.id,
          produto: {
            id: produto.id,
            nome: produto.nome,
            descricao: produto.descricao,
            preco: produto.preco,
            unidadeMedida: produto.unidadeMedida,
          },
          quantidade: 0,
          dataEntrega: null,
          subscricaoId: null,
        }
        produtosQuantidades.push(produtoQuantidade);
      }
    }
    return produtosQuantidades;
  }

  calculateTotalPrice() {
    this.precoTotal = 0;

    this.selectedEntregas.forEach(entrega => {
      entrega.produtosQuantidades.forEach(produtoQuantidade => {
        this.precoTotal += produtoQuantidade.produto.preco * produtoQuantidade.quantidade;
      });
    })
  }

  createSubscricao() {
    const createSubscricaoDto: CreateSubscricaoDto = {
      idCoprodutor: this.loginService.logedCoprodutor!.id,
      idOferta: this.oferta.id,
      subscriptionPeriodId: this.oferta.periodoSubscricaoId,
      formaPagamento: FormaPagamento[this.selectedFormaPagamento as keyof typeof FormaPagamento],
      formaFracionamento: FormaFracionamento[this.selectedFormaFracionamento as keyof typeof FormaFracionamento],
      entregas: this.selectedEntregas,
      amapId: this.amapService.amapId
    };

    this.subscricaoService.createSubscricao(createSubscricaoDto).subscribe({
      next: (response) => {
        this.clearInputs();
        this.router.navigate(['subscricoes']);
        this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Subscrição criado com sucesso' });
      },
      error: (error) => {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar subscrição' });
      },
    });
  }

  getFormasPagamentoOptions(): { label: string, value: FormaPagamento }[] {
    return Object.values(FormaPagamento)
      .filter((key) => {
        const enumValue = FormaPagamento[key as keyof typeof FormaPagamento];
        return isNaN(Number(key));
      }) 
      .map((value) => {
        const key = FormaPagamento[value as FormaPagamento];
        return {
          label: key,
          value: FormaPagamento[key as keyof typeof FormaPagamento]
        };
      });
  }

  getFormasFracionamentoOptions(): { label: string, value: FormaFracionamento }[] {
    return Object.keys(this.formasFracionamento)
      .filter((key) => isNaN(Number(key))) 
      .map((key) => {
        return {
          label: key,
          value: FormaFracionamento[key as keyof typeof FormaFracionamento]
        };
      });
  }

  GetFormasFracionamentoValues(formasFracionamento: FormaFracionamento[]): string[] {
    var formasFracionamentoValues: string[] = [];

    formasFracionamento.forEach(formaFracionamento => {
      formasFracionamentoValues.push(FormaFracionamento[formaFracionamento]);
    });

    return formasFracionamentoValues;
  }

  GetFormasPagamentoValues(formasPagamento: FormaPagamento[]): string[] {
    var formasPagamentoValues: string[] = [];

    formasPagamento.forEach(formasPagamento => {
      formasPagamentoValues.push(FormaPagamento[formasPagamento]);
    });

    return formasPagamentoValues;
  }

  clearInputs() {
    this.precoTotal = 0;
    this.selectedFormaFracionamento = "";
    this.selectedFormaPagamento = "";

  }

  showProdutoQuantidadeDialog(dataEntrega: string) {
    this.entregas.forEach(entrega => {
      if(entrega.dataEntrega == dataEntrega) {
        this.produtosQuantidades = entrega.produtosQuantidades;
      }
    });

    this.produtoQuantidadeDialogVisible = true;
  }
}
