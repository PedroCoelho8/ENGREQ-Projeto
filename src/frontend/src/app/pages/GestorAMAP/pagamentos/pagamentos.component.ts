import { Component, OnInit } from '@angular/core';
import { PagamentoModel } from '../../../models/pagamento.model';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { CoprodutorService } from '../../../services/coprodutor.service';
import { CoprodutorModel } from '../../../models/coprodutor.model';
import { MessageService } from 'primeng/api';
import { DialogModule } from 'primeng/dialog';
import { EstadoPagamentosNamePipe } from '../../../pipes/estado-pagamento.pipe';
import { SelectButtonModule } from 'primeng/selectbutton';
import { FormsModule } from '@angular/forms';
import { NgIf } from '@angular/common';
import { ProdutorService } from '../../../services/produtor.service';
import { ProdutorModel } from '../../../models/produtor.model';
import { ContaCorrenteService } from '../../../services/conta-corrente.service';

@Component({
  selector: 'app-pagamentos',
  standalone: true,
  imports: [TableModule, ButtonModule, DialogModule, EstadoPagamentosNamePipe, SelectButtonModule, FormsModule, NgIf],
  templateUrl: './pagamentos.component.html',
  styleUrl: './pagamentos.component.scss'
})
export class PagamentosComponent implements OnInit {
  options: any[] = [{ label: 'Produtores', value: 'produtores' },{ label: 'Co-produtores', value: 'coprodutores' }];
  value: string = 'coprodutores';

  coprodutores!: CoprodutorModel[];
  produtores!: ProdutorModel[];

  pagamentos!: PagamentoModel[];
  pagamentosDialogVisible: boolean = false;

  coprodutoresTableVisible!: boolean;
  produtoresTableVisible!: boolean;

  constructor(
    private coprodutorService: CoprodutorService,
    private produtorService: ProdutorService,
    private contaCorrentService: ContaCorrenteService,
    private messageService: MessageService
  ){}

  ngOnInit(): void {
    this.coprodutoresTableVisible = true;
    this.coprodutorService.getCoprodutores().subscribe({
      next: (data) => {
        this.coprodutores = data
      },
      error: (error) => {
        console.error('Error fetching coprodutores:', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar Coprodutores' });
      },
    });

    this.produtorService.getProdutores().subscribe({
      next: (data) => {
        this.produtores = data
      },
      error: (error) => {
        console.error('Error fetching produtores:', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar Produtores' });
      },
    });
  }

  refreshCoprodutores() {
    this.coprodutorService.getCoprodutores().subscribe({
      next: (data) => {
        this.coprodutores = data
      },
      error: (error) => {
        console.error('Error fetching coprodutores:', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar Coprodutores' });
      },
    });
  }

  calculateTotalEmDivida(coprodutor: CoprodutorModel): number {
    let totalEmDivida = 0;

    coprodutor.pagamentos.forEach(pagamento => {
      if(pagamento.estadoPagamento == 0) {
        totalEmDivida += pagamento.quantia;
      }
    });

    return totalEmDivida;
  }

  openPagamentosDialog(coprodutor: CoprodutorModel | ProdutorModel) {
    this.pagamentos = coprodutor.pagamentos;
    this.pagamentos.sort((a, b) => new Date(a.dataPagamento).getTime() - new Date(b.dataPagamento).getTime());
    this.pagamentosDialogVisible = true;
  }

  onValueChange(newValue: any) {

    switch(newValue) {
      case 'produtores':
        this.coprodutoresTableVisible = false
        this.produtoresTableVisible = true;
        break;
      case 'coprodutores':
        this.produtoresTableVisible = false;
        this.coprodutoresTableVisible = true;
        break;
      default:
        this.produtoresTableVisible = false;
        this.coprodutoresTableVisible = true;
    }
  }

  refreshProdutores() {
    this.produtorService.getProdutores().subscribe({
      next: (data) => {
        this.produtores = data
      },
      error: (error) => {
        console.error('Error fetching produtores:', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar Produtores' });
      },
    });
  }

  calculateTotalAReceber(produtor: ProdutorModel) : number{
    let totalAReceber = 0;

    produtor.pagamentos.forEach(pagamento => {
      if(pagamento.estadoPagamento == 0) {
        totalAReceber += pagamento.quantia;
      }
    });

    return totalAReceber;
  }

  getNomePorIdProdutor(id: string): string {
    const produtor = this.produtores.find(p => p.id === id);

    return produtor ? produtor.nome : 'Produtor Desconhecido';
  }

  getNomePorIdCoprodutor(id: string): string {
    const coprodutor = this.coprodutores.find(c => c.id === id);
    return coprodutor ? coprodutor.nome : 'Coprodutor Desconhecido';
  }

  atualizarContasCorrentes() {
    this.contaCorrentService.atualizarContasCorrentes().subscribe({
      next: (data) => {
        this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Contas Correntes atualizadas com sucesso' });
      },
      error: (error) => {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao atualizar contas correntes' });
      },
    });
  }
}
