export interface PagamentoModel {
    id: string;
    subscricaoId: string;
    dataPagamento: Date;
    remetenteId: string;
    remetenteIban: string;
    destinatarioId: string;
    destinatarioIban: string;
    quantia: number;
    estadoPagamento: number;
}
