import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'tipoOfertaName',
  standalone: true,
})
export class TipoOfertaNamePipe implements PipeTransform {
  private readonly TipoOfertaEnum: { [key: number]: string } = {
    0: 'Produtos',
    1: 'Cabaz'
  };

  transform(value: number): string {
    return this.TipoOfertaEnum[value] || 'Desconhecido';
  }
}