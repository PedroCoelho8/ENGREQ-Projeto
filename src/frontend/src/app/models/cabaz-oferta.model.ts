import { CabazModel } from "./cabaz.model";

export interface CabazOfertaModel {
    ofertaId: string;
    cabazId: string;
    cabaz: CabazModel;
    dataEntrega: string;
}