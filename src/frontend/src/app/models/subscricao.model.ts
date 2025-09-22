import { CoprodutorModel } from "./coprodutor.model";
import { EntregaModel } from "./entrega.model";
import { PagamentoModel } from "./pagamento.model";

export interface SubscricaoModel {
    id: string;
    idCoprodutor: string;
    coprodutor: CoprodutorModel;
    idOferta: string;
    subscriptionPeriodId: string;
    estadoSubscricao: number;
    formaPagamento: number;
    formaFracionamento: number;
    pagamentos: PagamentoModel[];
    entregas: EntregaModel[];
}
  