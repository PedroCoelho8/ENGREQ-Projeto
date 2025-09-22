import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'estadoEntregaName',
  standalone: true,
})
export class EstadoEntregaNamePipe implements PipeTransform {
  private readonly EstadoEntregaEnum: { [key: number]: string } = {
    0: 'Pendente',
    1: 'Finalizada'
  };

  transform(value: number): string {
    return this.EstadoEntregaEnum[value] || 'Desconhecido';
  }
}