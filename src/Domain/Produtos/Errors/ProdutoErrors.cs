using FluentResults;

namespace Domain.Produtos.Errors;
    public class ProdutosErrors
    {
        public const string ProdutoNaoExisteErrorCode = "Produto.NãoExiste";
        public const string ProdutoNaoExisteErrorMessage = "O produto não existe.";
        public const string ProdutosNaoExistemErrorCode = "Produto.NãoExiste,";
        public const string ProdutosNaoExistemErrorMessage = "Os produtos não existem.";
        public const string NomeProdutoObrigatorioErrorCode = "Produto.NomeObrigatório";
        public const string NomeProdutoObrigatorioErrorMessage = "O nome do produto é obrigatório.";
        public const string DescricaoProdutoObrigatorioErrorCode = "Produto.DescricaoObrigatório";
        public const string DescricaoProdutoObrigatorioErrorMessage = "A Descricao é obrigatório.";
        public const string PrecoProdutoObrigatorioErrorCode = "Produto.PreçoObrigatório";
        public const string PrecoProdutoObrigatorioErrorMessage = "O preço tem de ser maior que 0.";
        public const string UnidadeMedidaProdutoObrigatoriaErrorCode = "Produto.UnidadeMedidaObrigatória";
        public const string UnidadeMedidaProdutoObrigatoriaErrorMessage = "A UnidadeMedida é obrigatória.";
        public const string FotografiaObrigatoriaErrorCode = "Produto.FotografiaObrigatória";
        public const string FotografiaObrigatoriaErrorMessage = "A Fotografia é obrigatória.";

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
    }