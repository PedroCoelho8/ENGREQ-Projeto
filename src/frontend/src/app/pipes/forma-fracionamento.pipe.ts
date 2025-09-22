import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'formaFracionamentoName',
  standalone: true,
})
export class FormaFracionamentoNamePipe implements PipeTransform {
  private readonly FormaFracionamentoEnum: { [key: number]: string } = {
    0: 'Mensal',
    1: 'Trimestral'
  };

  transform(value: number): string {
    return this.FormaFracionamentoEnum[value] || 'Desconhecido';
  }
}
