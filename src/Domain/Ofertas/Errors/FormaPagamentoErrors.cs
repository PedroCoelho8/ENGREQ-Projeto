using FluentResults;

namespace Domain.Ofertas.Errors;

public class FormaPagamentoErrors
{

	public const string FormaPagamentoNaoExisteErrorCode = "Oferta.FormaPagamentoNaoExiste";
	public const string FormaPagamentoNaoExisteErrorMessage = "A forma de pagamento não está disponível.";
	public const string FormaFracionamentoIncorretaErrorCode = "Oferta.FormaFracioanmentoNaoExiste";
	public const string FormaFracionamentoIncorretaErrorMessage = "A forma de fracioanmento não está disponível.";

	public static readonly Error FormaPagamentoIncorreta =
		new Error(FormaPagamentoNaoExisteErrorCode).WithMetadata("Message", FormaPagamentoNaoExisteErrorMessage);
	public static readonly Error FormaFracionamentoIncorreta =
		new Error(FormaFracionamentoIncorretaErrorCode).WithMetadata("Message", FormaFracionamentoIncorretaErrorMessage);

}