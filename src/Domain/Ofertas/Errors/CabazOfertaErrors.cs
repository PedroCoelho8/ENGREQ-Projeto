using FluentResults;

namespace Domain.Ofertas.Errors;
public class CabazOfertaErrors
{
	public const string CabazNaoExisteErrorCode = "CabazOferta.NãoExiste";
	public const string CabazNaoExisteErrorMessage = "O CabazOferta não existe.";
	public const string NomeCabazObrigatorioErrorCode = "CabazOferta.NomeObrigatório";
	public const string NomeCabazObrigatorioErrorMessage = "O nome do CabazOferta é obrigatório.";
	public const string DescricaoCabazObrigatorioErrorCode = "CabazOferta.DescricaoObrigatório";
	public const string DescricaoCabazObrigatorioErrorMessage = "A Descricao é obrigatório.";
	public const string PrecoCabazObrigatorioErrorCode = "CabazOferta.PreçoObrigatório";
	public const string PrecoCabazObrigatorioErrorMessage = "O preço tem de ser maior que 0.";
	public const string UnidadeMedidaCabazObrigatoriaErrorCode = "CabazOferta.UnidadeMedidaObrigatória";
	public const string UnidadeMedidaCabazObrigatoriaErrorMessage = "A UnidadeMedida é obrigatória.";
	public const string ProdutoCabazObrigatoriaErrorCode = "CabazOferta.ProdutoObrigatório";
	public const string ProdutoCabazObrigatoriaErrorMessage = "Pelo menos um produto para criar um CabazOferta.";
	public const string FotografiaObrigatoriaErrorCode = "ProdutoOferta.FotografiaObrigatória";
	public const string FotografiaObrigatoriaErrorMessage = "A Fotografia é obrigatória.";
	public const string DatasEntregaErrorCode = "ProdutoOferta.DatasEntregaObrigatória";
	public const string DatasEntregaErrorMessage = "As datas de entrega são obrigatórias.";

	public static readonly Error CabazNaoExiste =
		new Error(CabazNaoExisteErrorCode).WithMetadata("Message", CabazNaoExisteErrorMessage);
	public static readonly Error NomeCabazObrigatorio =
		new Error(NomeCabazObrigatorioErrorCode).WithMetadata("Message", NomeCabazObrigatorioErrorMessage);
	public static readonly Error DescricaoCabazObrigatoria =
		new Error(DescricaoCabazObrigatorioErrorCode).WithMetadata("Message", DescricaoCabazObrigatorioErrorMessage);
	public static readonly Error PrecoCabazObrigatorio =
		new Error(PrecoCabazObrigatorioErrorCode).WithMetadata("Message", PrecoCabazObrigatorioErrorMessage);
	public static readonly Error UnidadeMedidaCabazObrigatoria =
		new Error(UnidadeMedidaCabazObrigatoriaErrorCode).WithMetadata("Message", UnidadeMedidaCabazObrigatoriaErrorMessage);
	public static readonly Error ProdutoCabazObrigatoria =
		new Error(ProdutoCabazObrigatoriaErrorCode).WithMetadata("Message", ProdutoCabazObrigatoriaErrorMessage);
	public static readonly Error FotografiaObrigatoria =
new Error(FotografiaObrigatoriaErrorCode).WithMetadata("Message", FotografiaObrigatoriaErrorMessage);
	public static readonly Error DatasEntregaObrigatorias =
		new Error(DatasEntregaErrorCode).WithMetadata("Message", DatasEntregaErrorMessage);
}