import { ProdutoModel } from "./produto.model";

export interface ProdutoQuantidade {
    subscricaoId: string | null;
    produtoId: string;
    produto: ProdutoModel;
    quantidade: number;
    dataEntrega: string | null;
}