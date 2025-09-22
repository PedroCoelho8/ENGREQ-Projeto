using Microsoft.EntityFrameworkCore;
using Domain.Produtos;
using BackendApi.Services.Interfaces.Repositories;

namespace BackendApi.Persistence.Dao.Repository;

public class ProdutoRepository(BackendContext amapContext) : IProdutoRepository
{
	private readonly BackendContext _context = amapContext;

	public async Task<Produto?> GetByIdAsync(Guid produtorId, CancellationToken cancellationToken = default)
		=> await _context.Produtos
			.Where(p => p.Id == produtorId)
			.FirstOrDefaultAsync(cancellationToken);

	public async Task<IEnumerable<Produto>> GetByIdsAsync(IEnumerable<Guid> produtoIds)
	{
		return await _context.Produtos.Where(p => produtoIds.Contains(p.Id)).ToListAsync();
	}
}