using FluentResults;

namespace Domain.Produtos.Errors;
    public class CabazErrors
    {
        public const string CabazNaoExisteErrorCode = "Cabaz.NãoExiste";
        public const string CabazNaoExisteErrorMessage = "O Cabaz não existe.";
        public const string NomeCabazObrigatorioErrorCode = "Cabaz.NomeObrigatório";
        public const string NomeCabazObrigatorioErrorMessage = "O nome do Cabaz é obrigatório.";
        public const string DescricaoCabazObrigatorioErrorCode = "Cabaz.DescricaoObrigatório";
        public const string DescricaoCabazObrigatorioErrorMessage = "A Descricao é obrigatório.";
        public const string PrecoCabazObrigatorioErrorCode = "Cabaz.PreçoObrigatório";
        public const string PrecoCabazObrigatorioErrorMessage = "O preço tem de ser maior que 0.";
        public const string UnidadeMedidaCabazObrigatoriaErrorCode = "Cabaz.UnidadeMedidaObrigatória";
        public const string UnidadeMedidaCabazObrigatoriaErrorMessage = "A UnidadeMedida é obrigatória.";
        public const string ProdutoCabazObrigatoriaErrorCode = "Cabaz.ProdutoObrigatório";
        public const string ProdutoCabazObrigatoriaErrorMessage = "Pelo menos um produto para criar um cabaz.";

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
    }