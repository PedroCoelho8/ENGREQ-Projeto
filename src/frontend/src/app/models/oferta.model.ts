import { CabazOfertaModel } from "./cabaz-oferta.model";
import { FormaFracionamento } from "./Constant/formaFracionamento.constant";
import { FormaPagamento } from "./Constant/formaPagamento.constant";
import { TipoOferta } from "./Constant/tipoOferta.constant";
import { ProdutoOfertaModel } from "./produto-oferta.model";
import { ProdutorModel } from "./produtor.model";
import { SubscriptionPeriodModel } from "./subscription-period.model";

export interface OfertaModel {
    id: string;
    produtorId: string;
    produtor: ProdutorModel;
    produtos: ProdutoOfertaModel[];
    cabazes: CabazOfertaModel[];
    formasPagamento: FormaPagamento[];
    formasFracionamento: FormaFracionamento[];
    periodoSubscricaoId: string;
    periodoSubscricao: SubscriptionPeriodModel;
    tipoOferta: TipoOferta;
    amapId: string;
}