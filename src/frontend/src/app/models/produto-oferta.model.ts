import { ProdutoModel } from "./produto.model";

export interface ProdutoOfertaModel {
    ofertaId: string;
    produtoId: string;
    produto: ProdutoModel;
    dataEntrega: string;
}