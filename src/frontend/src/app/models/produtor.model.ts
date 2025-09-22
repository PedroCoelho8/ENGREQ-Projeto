import { CatalogoModel } from "./catalogo.model";
import { OfertaModel } from "./oferta.model";
import { PagamentoModel } from "./pagamento.model";

export interface ProdutorModel {
    id: string;
    nome: string;
    email: string;
    iban: string;
    numeroTelefone: string;
    catalogo: CatalogoModel[];
    pagamentos: PagamentoModel[];
}