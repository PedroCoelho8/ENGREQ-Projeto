using FluentResults;

namespace Domain.Catalogos.Errors;

public static class CatalogoErrors
{
    public const string CatalogoNaoExisteErrorCode = "Catalogo.NaoExiste";
    public const string CatalogoNaoExisteErrorMessage = "O catálogo não existe.";

    public const string ProdutoDuplicadoErrorCode = "Produto.Duplicado";
    public const string ProdutoDuplicadoErrorMessage = "Já existe um produto com o mesmo nome e descrição.";

    public const string ProdutoAssociadoCabazErrorCode = "Produto.AssociadoCabaz";
    public const string ProdutoAssociadoCabazErrorMessage = "O produto não pode ser removido porque pertence a um cabaz.";

    public const string ProdutoNaoEncontradoErrorCode = "Produto.NaoEncontrado";
    public const string ProdutoNaoEncontradoErrorMessage = "O produto não foi encontrado.";

    public const string CabazInvalidoErrorCode = "Cabaz.Invalido";
    public const string CabazInvalidoErrorMessage = "O cabaz é inválido.";

    public const string CabazDuplicadoErrorCode = "Cabaz.Duplicado";
    public const string CabazDuplicadoErrorMessage = "Já existe um cabaz com o mesmo nome e descrição.";

    public const string CabazNaoEncontradoErrorCode = "Cabaz.NaoEncontrado";
    public const string CabazNaoEncontradoErrorMessage = "O cabaz não foi encontrado.";

    public static readonly Error CatalogoNaoExiste =
        new Error(CatalogoNaoExisteErrorCode).WithMetadata("Message", CatalogoNaoExisteErrorMessage);

    public static readonly Error ProdutoDuplicado =
        new Error(ProdutoDuplicadoErrorCode).WithMetadata("Message", ProdutoDuplicadoErrorMessage);

    public static readonly Error ProdutoAssociadoCabaz =
        new Error(ProdutoAssociadoCabazErrorCode).WithMetadata("Message", ProdutoAssociadoCabazErrorMessage);

    public static readonly Error ProdutoNaoEncontrado =
        new Error(ProdutoNaoEncontradoErrorCode).WithMetadata("Message", ProdutoNaoEncontradoErrorMessage);

    public static readonly Error CabazInvalido =
        new Error(CabazInvalidoErrorCode).WithMetadata("Message", CabazInvalidoErrorMessage);

    public static readonly Error CabazDuplicado =
        new Error(CabazDuplicadoErrorCode).WithMetadata("Message", CabazDuplicadoErrorMessage);

    public static readonly Error CabazNaoEncontrado =
        new Error(CabazNaoEncontradoErrorCode).WithMetadata("Message", CabazNaoEncontradoErrorMessage);
}
