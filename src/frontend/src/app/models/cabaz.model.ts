import { ProdutoModel } from './produto.model';

export interface CabazModel {
  id: string;
  nome: string;
  descricao: string;
  preco: number;
  unidadeMedida: string;
  produtos: ProdutoModel[];
  fotografia?: string;
}
