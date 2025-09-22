import { FormaFracionamento } from "../Constant/formaFracionamento.constant";
import { FormaPagamento } from "../Constant/formaPagamento.constant";
import { TipoOferta } from "../Constant/tipoOferta.constant";
import { CreateCabazOfertaDto } from "./createCabazOferta.dto";
import { CreateProdutoOfertaDto } from "./createProdutoOferta.dto";

export interface CreateOfertaDto {
    produtorId: string;
    produtos: CreateProdutoOfertaDto[];
    cabazes: CreateCabazOfertaDto[];
    formasPagamento: FormaPagamento[];
    formasFracionamento: FormaFracionamento[];
    periodoSubscricaoId: string;
    tipoOferta: TipoOferta;
    amapId: string;
}