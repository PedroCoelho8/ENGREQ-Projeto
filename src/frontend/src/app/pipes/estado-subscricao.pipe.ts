import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'estadoSubscricaoName',
  standalone: true,
})
export class EstadoSubscricaoNamePipe implements PipeTransform {
  private readonly EstadoSubscricaoEnum: { [key: number]: string } = {
    0: 'Rascunho',
    1: 'Submetida',
    2: 'Ativa',
    3: 'Completa'
  };

  transform(value: number): string {
    return this.EstadoSubscricaoEnum[value] || 'Desconhecido';
  }
}
