using BackendApi.Services.Interfaces.Repositories;
using Domain.Produtos;
using FluentResults;
using BackendApi.Models.Produtos;
using Domain.Produtos.Errors;
using BackendApi.Services.Interfaces;
namespace BackendApi.Services;


public class ProdutoService(IProdutoRepository produtoRepository) : IProdutoService
{
	private readonly IProdutoRepository _produtoRepository = produtoRepository ?? throw new ArgumentNullException(nameof(produtoRepository));

	public async Task<IEnumerable<Produto>> GetProdutosByIdAsync(IEnumerable<Guid> produtoIds)
	{
		return await _produtoRepository.GetByIdsAsync(produtoIds);
	}
}