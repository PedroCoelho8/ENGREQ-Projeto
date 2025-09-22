import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { DialogModule } from 'primeng/dialog';
import { TableModule } from 'primeng/table';
import { SubscriptionPeriodService } from '../../../services/subscription-period.service';
import { ProdutorService } from '../../../services/produtor.service';
import { OfertaService } from '../../../services/oferta.service';
import { MessageService } from 'primeng/api';
import { Router } from '@angular/router';
import { SubscriptionPeriodModel } from '../../../models/subscription-period.model';
import { CatalogoModel } from '../../../models/catalogo.model';
import { firstValueFrom } from 'rxjs';
import { CabazModel } from '../../../models/cabaz.model';
import { ProdutoModel } from '../../../models/produto.model';
import { CreateOfertaDto } from '../../../models/Dto/createOferta.dto';
import { CreateCabazOfertaDto } from '../../../models/Dto/createCabazOferta.dto';
import { FormaPagamento } from '../../../models/Constant/formaPagamento.constant';
import { FormaFracionamento } from '../../../models/Constant/formaFracionamento.constant';
import { TipoOferta } from '../../../models/Constant/tipoOferta.constant';
import { LoginService } from '../../../services/login.service';
import { AmapService } from '../../../services/amap.service';

@Component({
  selector: 'app-criar-oferta-cabaz',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, FormsModule, CheckboxModule, CommonModule],
  templateUrl: './criar-oferta-cabaz.component.html',
  styleUrl: './criar-oferta-cabaz.component.scss'
})
export class CriarOfertaCabazComponent implements OnInit {
  periodoSubscricaoId!: string;
  cabazes!: CabazModel[];

  produtoDialogVisible: boolean = false;
  produtos!: ProdutoModel[];
  selectedCabaz!: CabazModel;

  datasEntrega!: string[];
  selectedDatasEntrega: string[] = [];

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
      this.cabazes = catalogo.cabazes;
      this.datasEntrega = periodoSubscricao.deliveryDates;
    }
  }

  createOferta() {
    if(!this.validateOferta()) {
      return;
    }

    const createCabazesOfertaDto : CreateCabazOfertaDto[] = [];

    for(const dataEntrega of this.selectedDatasEntrega) {
      const cabazOfertaDto : CreateCabazOfertaDto = {
        cabazId : this.selectedCabaz.id,
        dataEntrega : dataEntrega
      }

      createCabazesOfertaDto.push(cabazOfertaDto);
    }

    const createOfertaDto: CreateOfertaDto = {
      produtorId: this.loginService.logedProdutor!.id,
      produtos: [], //Handled in a different page
      cabazes : createCabazesOfertaDto,
      formasPagamento: this.selectedFormasPagamento.map(item => FormaPagamento[item.name as keyof typeof FormaPagamento]),
      formasFracionamento: this.selectedFormasFracionamento.map(item => FormaFracionamento[item.name as keyof typeof FormaFracionamento]),
      periodoSubscricaoId: this.periodoSubscricaoId,
      tipoOferta : TipoOferta.Cabaz,
      amapId: this.amapService.amapId
    };

    console.log(createOfertaDto);
    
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
    if(this.selectedCabaz == undefined) {
      this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'Oferta tem que ter pelo menos um cabaz selecionado' })
      return false;
    }

    if(this.selectedDatasEntrega.length == 0) {
      this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'Oferta tem que ter pelo menos uma data de entrega selecionada' })
      return false;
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

    openProdutosDialog(cabaz: CabazModel) {
      this.produtos = cabaz.produtos;
      this.produtoDialogVisible = true;
    }
}
