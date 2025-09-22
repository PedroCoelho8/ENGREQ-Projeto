import { CabazModel } from "./cabaz.model";
import { OfertaModel } from "./oferta.model";
import { ProdutoModel } from "./produto.model";

export interface CatalogoModel {
    id: string;
    produtos: ProdutoModel[];
    cabazes: CabazModel[];
    iban: string;
    numeroTelefone: string;
    catalogo: CatalogoModel[];
    ofertas: OfertaModel[];
}