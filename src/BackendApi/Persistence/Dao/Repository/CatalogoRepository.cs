using Microsoft.EntityFrameworkCore;
using Domain.Catalogos;
using BackendApi.Services.Interfaces.Repositories;
using Domain.Produtos;

namespace BackendApi.Persistence.Dao.Repository;

public class CatalogoRepository(BackendContext amapContext) : ICatalogoRepository
{
	private readonly BackendContext _context = amapContext;

	public async Task<Catalogo?> GetByIdAsync(Guid catalogoId, CancellationToken cancellationToken = default)
		=> await _context.Catalogos
		.Where(c => c.Id == catalogoId)
		.Include(c => c.Cabazes)
		.ThenInclude(c => c.Produtos)
		.Include(c => c.Produtos)
		.AsTracking()
		.FirstOrDefaultAsync(cancellationToken);

	public async Task<Produto?> GetProdutoByIdAsync(Guid catalogoId, Guid produtoId, CancellationToken cancellationToken = default)
	=> await _context.Catalogos
		.Where(c => c.Id == catalogoId)
		.SelectMany(c => c.Produtos)
		.AsTracking()
		.FirstOrDefaultAsync(p => p.Id == produtoId, cancellationToken);
	public async Task<Cabaz?> GetCabazByIdAsync(Guid catalogoId, Guid cabazId, CancellationToken cancellationToken = default)
	=> await _context.Catalogos
		.Where(c => c.Id == catalogoId)
		.SelectMany(c => c.Cabazes)
		.AsTracking()
		.FirstOrDefaultAsync(p => p.Id == cabazId, cancellationToken);

	public async Task<List<Produto>> GetProdutosAsync(Guid catalogoId, CancellationToken cancellationToken = default)
	=> await _context.Catalogos
		.Where(c => c.Id == catalogoId)
		.SelectMany(c => c.Produtos)
		.AsTracking()
		.ToListAsync(cancellationToken);

	public async Task<List<Cabaz>> GetcabazesAsync(Guid catalogoId, CancellationToken cancellationToken = default)
	=> await _context.Catalogos
		.Where(c => c.Id == catalogoId)
		.SelectMany(c => c.Cabazes)
		.Include(c => c.Produtos)
		.AsTracking()
		.ToListAsync(cancellationToken);
}