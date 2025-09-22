import { CreateEntregaDto } from "./createEntrega.dto";
import { CreateProdutoQuantidadeDto } from "./createProdutoQuantidade.dto";

export interface CreateSubscricaoDto {
    idCoprodutor: string;
    idOferta: string;
    subscriptionPeriodId: string;
    formaPagamento: number;
    formaFracionamento: number;
    entregas: CreateEntregaDto[];
    amapId: string;
}
  