using Domain.Produtos.Errors;
using FluentResults;

namespace Domain.Produtos;

public class Produto
{
    public virtual Guid Id { get; set; }
    public virtual string Nome { get; protected set; }
    public virtual string Descricao { get; protected set; }
    public virtual byte[]? Fotografia { get; protected set; }
    public virtual decimal Preco { get; protected set; }
    public virtual string UnidadeMedida { get; protected set; }
    public Guid AmapId { get; set; }

    public Produto(string nome, string descricao, decimal preco, string unidadeMedida, byte[]? fotografia = null)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        UnidadeMedida = unidadeMedida;
        Fotografia = fotografia;
    }

    protected Produto() { }

    public static Result<Produto> Create(
    string nome,
    string descricao,
    decimal preco,
    string unidadeMedida,
    byte[]? fotografia = null)
    {
        if (string.IsNullOrEmpty(nome))
        {
            return Result.Fail(ProdutosErrors.NomeProdutoObrigatorio);
        }

        if (string.IsNullOrEmpty(descricao))
        {
            return Result.Fail(ProdutosErrors.DescricaoProdutoObrigatoria);
        }

        if (preco < 0)
        {
            return Result.Fail(ProdutosErrors.PrecoProdutoObrigatorio);
        }

        if (string.IsNullOrEmpty(unidadeMedida))
        {
            return Result.Fail(ProdutosErrors.UnidadeMedidaProdutoObrigatoria);
        }

        if (fotografia is not null && fotografia.Length <= 0)
        {
            return Result.Fail(ProdutosErrors.FotografiaObrigatoria);
        }

        return Result.Ok(new Produto(nome, descricao, preco, unidadeMedida, fotografia));
    }


    public Result Atualizar(
       string? nome = null,
       string? descricao = null,
       decimal? preco = null,
       string? unidadeMedida = null,
       byte[]? fotografia = null)
    {
        if (!string.IsNullOrWhiteSpace(nome))
        {
            Nome = nome;
        }

        if (!string.IsNullOrWhiteSpace(descricao))
        {
            Descricao = descricao;
        }

        if (!string.IsNullOrWhiteSpace(unidadeMedida))
        {
            UnidadeMedida = unidadeMedida;
        }

        if (preco.HasValue)
        {
            if (preco.Value < 0)
            {
                return Result.Fail(ProdutosErrors.PrecoProdutoObrigatorio);
            }
            Preco = preco.Value;
        }

        if (fotografia != null && fotografia.Length > 0)
        {
            Fotografia = fotografia;
        }

        return Result.Ok();
    }

}
