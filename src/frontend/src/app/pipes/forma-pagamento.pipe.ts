import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'formaPagamentoName',
  standalone: true,
})
export class FormaPagamentoNamePipe implements PipeTransform {
  private readonly FormaPagamentoEnum: { [key: number]: string } = {
    0: 'Dinheiro',
    1: 'Transferência',
    2: 'Mbway'
  };

  transform(value: number): string {
    return this.FormaPagamentoEnum[value] || 'Desconhecido';
  }
}
