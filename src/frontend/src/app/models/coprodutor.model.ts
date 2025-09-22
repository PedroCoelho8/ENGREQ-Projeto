import { ContaCorrenteModel } from "./conta-corrente.model";
import { PagamentoModel } from "./pagamento.model";

export interface CoprodutorModel {
    id: string;
    nome: string;
    email: string;
    iban: string;
    numeroTelefone: string;
    pagamentos: PagamentoModel[];
    contaCorrente: ContaCorrenteModel;
}