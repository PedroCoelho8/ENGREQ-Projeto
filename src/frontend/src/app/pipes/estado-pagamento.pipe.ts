import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'estadoPagamentoName',
  standalone: true,
})
export class EstadoPagamentosNamePipe implements PipeTransform {
  private readonly EstadoPagamentoEnum: { [key: number]: string } = {
    0: 'Pendente',
    1: 'Finalizado'
  };

  transform(value: number): string {
    return this.EstadoPagamentoEnum[value] || 'Desconhecido';
  }
}