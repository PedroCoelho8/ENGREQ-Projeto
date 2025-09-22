import { ProdutoQuantidade } from "./produto-quantidade.model";

export interface EntregaModel {
    id: string;
    subscricaoId: string;
    dataEntrega: Date;
    estadoEntrega: number;
    produtosQuantidades: ProdutoQuantidade[];
}