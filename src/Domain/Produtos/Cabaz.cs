using Domain.Produtos.Errors;
using FluentResults;

namespace Domain.Produtos;

public class Cabaz
{
	public virtual Guid Id { get; protected set; } = Guid.NewGuid();
	public virtual string Nome { get; protected set; }
	public virtual string Descricao { get; protected set; }
	public virtual decimal Preco { get; protected set; }
	public virtual string UnidadeMedida { get; protected set; }
	public virtual List<Produto> Produtos { get; protected set; } = [];
	public virtual byte[]? Fotografia { get; protected set; }
	public Guid AmapId { get; set; }

	protected Cabaz() { }

	private Cabaz(string nome, string descricao, decimal preco, string unidadeMedida, byte[]? fotografia = null)
	{
		Nome = nome ?? throw new ArgumentNullException(nameof(nome));
		Descricao = descricao ?? throw new ArgumentNullException(nameof(descricao));
		Preco = preco >= 0 ? preco : throw new ArgumentOutOfRangeException(nameof(preco), "O preço não pode ser negativo.");
		UnidadeMedida = unidadeMedida ?? throw new ArgumentNullException(nameof(unidadeMedida));
		Fotografia = fotografia;
	}

	public static Result<Cabaz> Create(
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

		// if (string.IsNullOrEmpty(unidadeMedida))
		// {
		// 	return Result.Fail(ProdutosErrors.UnidadeMedidaProdutoObrigatoria);
		// }

		return Result.Ok(new Cabaz(nome, descricao, preco, unidadeMedida, fotografia));
	}

	public Result<Produto> AdicionarProduto(Produto produto)
	{
		if (Produtos.Any(p => p.Nome.Equals(produto.Nome, StringComparison.OrdinalIgnoreCase) &&
							  p.Descricao.Equals(produto.Descricao, StringComparison.OrdinalIgnoreCase)))
		{
			return Result.Fail("Já existe esse produto no cabaz.");
		}

		Produtos.Add(produto);
		return Result.Ok(produto);
	}

	public Result RemoverProduto(Guid Id)
	{
		if (!Produtos.Any(p => p.Id == Id))
		{
			return Result.Fail("O produto não pode ser removido porque não pertence a um cabaz");
		}

		Produtos.Remove(Produtos.First(p => p.Id == Id));

		return Result.Ok();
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
