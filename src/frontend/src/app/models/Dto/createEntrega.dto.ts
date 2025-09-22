import { ProdutoQuantidade } from "../produto-quantidade.model";

export interface CreateEntregaDto {
    dataEntrega: string;
    produtosQuantidades: ProdutoQuantidade[];
}