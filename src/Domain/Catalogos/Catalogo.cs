using Domain.Catalogos.Errors;
using Domain.Produtores;
using Domain.Produtos;
using FluentResults;

namespace Domain.Catalogos;

public class Catalogo
{
    public virtual Guid Id { get; protected set; } = Guid.NewGuid();
    public virtual List<Produto> Produtos { get; protected set; } = [];
    public virtual List<Cabaz> Cabazes { get; protected set; } = [];

    public Catalogo() { }

    public Result<Produto> AdicionarProduto(Produto produto)
    {
        if (Produtos.Any(p => p.Nome.Equals(produto.Nome, StringComparison.OrdinalIgnoreCase) &&
                              p.Descricao.Equals(produto.Descricao, StringComparison.OrdinalIgnoreCase)))
        {
            return Result.Fail(CatalogoErrors.ProdutoDuplicado);
        }

        Produtos.Add(produto);
        return Result.Ok(produto);
    }

    public Result RemoverProduto(Guid id)
    {
        if (Cabazes.Any(cb => cb.Produtos.Any(p => p.Id == id)))
        {
            return Result.Fail(CatalogoErrors.ProdutoAssociadoCabaz);
        }

        var produto = Produtos.FirstOrDefault(p => p.Id == id);
        if (produto == null)
        {
            return Result.Fail(CatalogoErrors.ProdutoNaoEncontrado);
        }

        Produtos.Remove(produto);
        return Result.Ok();
    }

    public Result<Cabaz> AdicionarCabaz(Cabaz cabaz)
    {
        if (cabaz == null)
        {
            return Result.Fail(CatalogoErrors.CabazInvalido);
        }

        if (Cabazes.Any(cb => cb.Nome.Equals(cabaz.Nome, StringComparison.OrdinalIgnoreCase) &&
                              cb.Descricao.Equals(cabaz.Descricao, StringComparison.OrdinalIgnoreCase)))
        {
            return Result.Fail(CatalogoErrors.CabazDuplicado);
        }

        Cabazes.Add(cabaz);
        return Result.Ok(cabaz);
    }

    public Result RemoverCabaz(Guid id)
    {
        var cabaz = Cabazes.FirstOrDefault(cb => cb.Id == id);
        if (cabaz == null)
        {
            return Result.Fail(CatalogoErrors.CabazNaoEncontrado);
        }

        Cabazes.Remove(cabaz);
        return Result.Ok();
    }
}
