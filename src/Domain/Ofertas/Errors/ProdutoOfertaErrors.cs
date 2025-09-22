using FluentResults;

namespace Domain.Ofertas.Errors;
public class ProdutoOfertaErrors
{
	public const string ProdutoNaoExisteErrorCode = "ProdutoOferta.NãoExiste";
	public const string ProdutoNaoExisteErrorMessage = "O ProdutoOferta não existe.";
	public const string ProdutosNaoExistemErrorCode = "ProdutoOferta.NãoExiste,";
	public const string ProdutosNaoExistemErrorMessage = "Os produtos não existem.";
	public const string NomeProdutoObrigatorioErrorCode = "ProdutoOferta.NomeObrigatório";
	public const string NomeProdutoObrigatorioErrorMessage = "O nome do ProdutoOferta é obrigatório.";
	public const string DescricaoProdutoObrigatorioErrorCode = "ProdutoOferta.DescricaoObrigatório";
	public const string DescricaoProdutoObrigatorioErrorMessage = "A Descricao é obrigatório.";
	public const string PrecoProdutoObrigatorioErrorCode = "ProdutoOferta.PreçoObrigatório";
	public const string PrecoProdutoObrigatorioErrorMessage = "O preço tem de ser maior que 0.";
	public const string UnidadeMedidaProdutoObrigatoriaErrorCode = "ProdutoOferta.UnidadeMedidaObrigatória";
	public const string UnidadeMedidaProdutoObrigatoriaErrorMessage = "A UnidadeMedida é obrigatória.";
	public const string FotografiaObrigatoriaErrorCode = "ProdutoOferta.FotografiaObrigatória";
	public const string FotografiaObrigatoriaErrorMessage = "A Fotografia é obrigatória.";
	public const string DatasEntregaErrorCode = "ProdutoOferta.DatasEntregaObrigatória";
	public const string DatasEntregaErrorMessage = "As datas de entrega são obrigatórias.";

	public static readonly Error ProdutoNaoExiste =
		new Error(ProdutoNaoExisteErrorCode).WithMetadata("Message", ProdutoNaoExisteErrorMessage);
	public static readonly Error ProdutosNaoExistem =
		new Error(ProdutosNaoExistemErrorCode).WithMetadata("Message", ProdutosNaoExistemErrorMessage);
	public static readonly Error NomeProdutoObrigatorio =
		new Error(NomeProdutoObrigatorioErrorCode).WithMetadata("Message", NomeProdutoObrigatorioErrorMessage);
	public static readonly Error DescricaoProdutoObrigatoria =
		new Error(DescricaoProdutoObrigatorioErrorCode).WithMetadata("Message", DescricaoProdutoObrigatorioErrorMessage);
	public static readonly Error PrecoProdutoObrigatorio =
		new Error(PrecoProdutoObrigatorioErrorCode).WithMetadata("Message", PrecoProdutoObrigatorioErrorMessage);
	public static readonly Error UnidadeMedidaProdutoObrigatoria =
		new Error(UnidadeMedidaProdutoObrigatoriaErrorCode).WithMetadata("Message", UnidadeMedidaProdutoObrigatoriaErrorMessage);
	public static readonly Error FotografiaObrigatoria =
		new Error(FotografiaObrigatoriaErrorCode).WithMetadata("Message", FotografiaObrigatoriaErrorMessage);
	public static readonly Error DatasEntregaObrigatorias =
		new Error(DatasEntregaErrorCode).WithMetadata("Message", DatasEntregaErrorMessage);
}