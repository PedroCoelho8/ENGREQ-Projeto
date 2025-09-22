import { Component } from '@angular/core';
import { SubscricaoService } from '../../../services/subscricao.service';
import { OfertaService } from '../../../services/oferta.service';
import { MessageService } from 'primeng/api';
import { ActivatedRoute, Router } from '@angular/router';
import { OfertaModel } from '../../../models/oferta.model';
import { CreateEntregaDto } from '../../../models/Dto/createEntrega.dto';
import { TipoOferta } from '../../../models/Constant/tipoOferta.constant';
import { ProdutoQuantidade } from '../../../models/produto-quantidade.model';
import { FormaFracionamento } from '../../../models/Constant/formaFracionamento.constant';
import { FormaPagamento } from '../../../models/Constant/formaPagamento.constant';
import { FormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { TableModule } from 'primeng/table';
import { InputNumberModule } from 'primeng/inputnumber';
import { ButtonModule } from 'primeng/button';
import { MultiSelectModule } from 'primeng/multiselect';
import { NgFor, NgIf } from '@angular/common';
import { DialogModule } from 'primeng/dialog';
import { CreateSubscricaoDto } from '../../../models/Dto/createSubscricao.dto';
import { ProdutoModel } from '../../../models/produto.model';
import { LoginService } from '../../../services/login.service';
import { AmapService } from '../../../services/amap.service';

interface EntregaQuantidade {
  entrega: CreateEntregaDto
  quantidade: number
}

@Component({
  selector: 'app-subscricao-cabaz',
  standalone: true,
  imports: [FormsModule, DropdownModule, TableModule,
    InputNumberModule, ButtonModule, MultiSelectModule,
    NgIf, NgFor, DialogModule],
  templateUrl: './subscricao-cabaz.component.html',
  styleUrl: './subscricao-cabaz.component.scss'
})
export class SubscricaoCabazComponent {

  oferta!: OfertaModel;
  entregasQuantidade!: EntregaQuantidade[];
  selectedEntregasQuantidade!: EntregaQuantidade[];
  produtosQuantidades!: ProdutoQuantidade[];

  precoTotal: number = 0;

  formasPagamento!: string[];
  formasFracionamento!: string[];
  selectedFormaPagamento!: string;
  selectedFormaFracionamento!: string;

  produtoQuantidadeDialogVisible: boolean = false;

  produtos!: ProdutoModel[];
  produtoDialogVisible: boolean = false;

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
          this.entregasQuantidade = this.createEntregas(this.oferta);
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

  createEntregas(oferta: OfertaModel): EntregaQuantidade[] {
      const entregasQuantidade: EntregaQuantidade[] = [];
    
      var datasEntrega = this.getDatasEntrega(oferta).split(',').map(date => date.trim());
      datasEntrega.forEach((dataEntrega) => {
        const produtosQuantidades = this.createProdutosQuantidades(oferta).map((pq) => ({
          ...pq,
          dataEntrega,
        }));
    
        const createEntregaDto: CreateEntregaDto = {
          dataEntrega : dataEntrega,
          produtosQuantidades : produtosQuantidades,
        };

        const entregaQuantidade: EntregaQuantidade = {
          entrega: createEntregaDto,
          quantidade: 0
        } 
    
        entregasQuantidade.push(entregaQuantidade);
      });
    
      return entregasQuantidade;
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
  
    createProdutosQuantidades(oferta: OfertaModel): ProdutoQuantidade[] {
      const produtosQuantidades : ProdutoQuantidade [] = [];
    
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
      return produtosQuantidades;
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

      clearInputs() {
        this.precoTotal = 0;
        this.selectedFormaFracionamento = "";
        this.selectedFormaPagamento = "";
      }

      calculateTotalPrice() {
        this.precoTotal = 0;

        var precoCabaz = this.oferta.cabazes[0].cabaz.produtos.reduce((total, produto) => total + produto.preco, 0);
        this.selectedEntregasQuantidade.forEach(entregaQuantidade => {
          this.precoTotal += precoCabaz * entregaQuantidade.quantidade;
        })
      }
      
        createSubscricao() {
          const createSubscricaoDto: CreateSubscricaoDto = {
            idCoprodutor: this.loginService.logedCoprodutor!.id,
            idOferta: this.oferta.id,
            subscriptionPeriodId: this.oferta.periodoSubscricaoId,
            formaPagamento: FormaPagamento[this.selectedFormaPagamento as keyof typeof FormaPagamento],
            formaFracionamento: FormaFracionamento[this.selectedFormaFracionamento as keyof typeof FormaFracionamento],
            entregas: this.getCreateEntregaDto(),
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

        getCreateEntregaDto() : CreateEntregaDto[] {
          const entregas : CreateEntregaDto[] = [];

          for(const entregaQuantidade of this.selectedEntregasQuantidade) {
            for(const produtoQuantidade of entregaQuantidade.entrega.produtosQuantidades) {
              produtoQuantidade.quantidade = entregaQuantidade.quantidade;
            }

            entregas.push(entregaQuantidade.entrega);
          }

          return entregas;
        }

        openProdutosDialog() {
          this.produtos = this.oferta.cabazes[0].cabaz.produtos;
          this.produtoDialogVisible = true;
        }

}
