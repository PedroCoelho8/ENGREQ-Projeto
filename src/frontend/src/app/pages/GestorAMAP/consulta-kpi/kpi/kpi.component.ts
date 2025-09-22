import { NgIf } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { SelectButtonModule } from 'primeng/selectbutton';
import { TableModule } from 'primeng/table';
import { ProdutorModel } from '../../../../models/produtor.model';
import { ValorEntreguePorEntregaComponent } from '../valor-entregue-por-entrega/valor-entregue-por-entrega.component';
import { ValorEntreguePorPeriodoComponent } from '../valor-entregue-por-periodo/valor-entregue-por-periodo.component';
import { ValorMedioSubscritoPorEntregaComponent } from '../valor-medio-subscrito-por-entrega/valor-medio-subscrito-por-entrega.component';
import { ValorMedioSubscritoPorPeriodoComponent } from '../valor-medio-subscrito-por-periodo/valor-medio-subscrito-por-periodo.component';

@Component({
  selector: 'app-kpi',
  standalone: true,
  imports: [TableModule, ButtonModule, SelectButtonModule, FormsModule, NgIf,
     ValorEntreguePorEntregaComponent, ValorEntreguePorPeriodoComponent,
    ValorMedioSubscritoPorEntregaComponent, ValorMedioSubscritoPorPeriodoComponent],
  templateUrl: './kpi.component.html',
  styleUrl: './kpi.component.scss'
})
export class KpiComponent implements OnInit {
  options: any[] = [
    { label: 'Valor Entregue por Entrega', value: '0' },
    { label: 'Valor Entregue por Período', value: '1' },
    { label: 'Valor Médio Subscrito por Entrega', value: '2' },
    { label: 'Valor Médio Subscrito por Período', value: '3' }
  ];
  value: string = '0';

  showValorEntreguePorEntrega!: boolean;
  showValorEntreguePorPeriodo!: boolean;
  showValorMedioSubscritoPorEntrega!: boolean;
  showValorMedioSubscritoPorPeriodo!: boolean;

  produtores!: ProdutorModel[];
  produtoresTableVisible!: boolean;

  ngOnInit(): void {
    this.showValorEntreguePorEntrega = true;
  }

  onValueChange(newValue: any) {
    switch(newValue) {
      case '0':
        this.showValorEntreguePorPeriodo = false;
        this.showValorMedioSubscritoPorEntrega = false;
        this.showValorMedioSubscritoPorPeriodo = false;
        this.showValorEntreguePorEntrega = true;
        break;
      case '1':
        this.showValorEntreguePorEntrega = false;
        this.showValorMedioSubscritoPorEntrega = false;
        this.showValorMedioSubscritoPorPeriodo = false;
        this.showValorEntreguePorPeriodo = true;
        break;
      case '2':
        this.showValorEntreguePorEntrega = false;
        this.showValorEntreguePorPeriodo = false;
        this.showValorMedioSubscritoPorPeriodo = false;
        this.showValorMedioSubscritoPorEntrega = true;
        break;
      case '3':
        this.showValorEntreguePorEntrega = false;
        this.showValorEntreguePorPeriodo = false;
        this.showValorMedioSubscritoPorEntrega = false;
        this.showValorMedioSubscritoPorPeriodo = true;
        break;
      default:
        this.showValorEntreguePorPeriodo = false;
        this.showValorMedioSubscritoPorEntrega = false;
        this.showValorMedioSubscritoPorPeriodo = false;
        this.showValorEntreguePorEntrega = true;
    }
  }
}
