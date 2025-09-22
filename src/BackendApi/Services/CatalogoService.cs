using BackendApi.Services.Interfaces.Repositories;
using Domain.Catalogos;
using Domain.Produtos;
using FluentResults;
using BackendApi.Services.Interfaces.UnitOfWork;
using Domain.Produtos.Errors;
using BackendApi.Models.Produtos;

namespace BackendApi.Services;

public class CatalogoService(ICatalogoRepository catalogoRepository, IUnitOfWork unitOfWork)
{
	private readonly ICatalogoRepository _catalogoRepository = catalogoRepository;
	private readonly IUnitOfWork _unitOfWork = unitOfWork;

	public async Task<Result<Produto>> AddProdutoAsync(Guid catalogoId, CreateProdutoRequest produtoRequest, CancellationToken cancellationToken)
	{
		Catalogo? catalogo = await _catalogoRepository.GetByIdAsync(catalogoId, cancellationToken);

		if (catalogo is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		byte[]? fotografiaBytes = null;

		if (produtoRequest.Fotografia != null && produtoRequest.Fotografia.Length > 0)
		{
			using var memoryStream = new MemoryStream();
			await produtoRequest.Fotografia.CopyToAsync(memoryStream, cancellationToken);
			fotografiaBytes = memoryStream.ToArray();
		}

		Result<Produto> produtoResult = Produto.Create(
			produtoRequest.Nome,
			produtoRequest.Descricao,
			produtoRequest.Preco,
			produtoRequest.UnidadeMedida,
			fotografiaBytes);

		if (produtoResult.IsFailed)
		{
			return Result.Fail(produtoResult.Errors);
		}

		Result<Produto> produto = catalogo.AdicionarProduto(produtoResult.Value);
		if (produto.IsFailed)
		{
			return Result.Fail(produto.Errors);
		}

		await _unitOfWork.SaveChangesAsync();

		return produto.Value;
	}

	public async Task<Result<GetProdutoResponse>> GetprodutoAsync(Guid catalogoId,
		Guid produtoId,
		CancellationToken cancellationToken = default)
	{
		Produto? produto = await _catalogoRepository.GetProdutoByIdAsync(catalogoId, produtoId, cancellationToken: cancellationToken);

		if (produto is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		var produtoResponse = new GetProdutoResponse(
		produto.Id,
		produto.Nome,
		produto.Descricao,
		produto.Preco,
		produto.UnidadeMedida,
		produto.Fotografia);

		return Result.Ok(produtoResponse);
	}

	public async Task<Result<GetCabazResponse>> GetcabazAsync(Guid catalogoId,
		Guid cabazId,
		CancellationToken cancellationToken = default)
	{
		Cabaz? cabaz = await _catalogoRepository.GetCabazByIdAsync(catalogoId, cabazId, cancellationToken: cancellationToken);

		if (cabaz is null)
		{
			return Result.Fail(CabazErrors.CabazNaoExiste);
		}

		var produtoResponse = new GetCabazResponse(
		cabaz.Id,
		cabaz.Nome,
		cabaz.Descricao,
		cabaz.Preco,
		cabaz.UnidadeMedida,
		cabaz.Produtos.Select(produto=> new GetProdutoResponse(
			produto.Id,
			produto.Nome,
			produto.Descricao,
			produto.Preco,
			produto.UnidadeMedida,
			produto.Fotografia
		)).ToList(),
		cabaz.Fotografia);

		return Result.Ok(produtoResponse);
	}
	public async Task<Result<List<GetProdutoResponse>>> GetprodutosAsync(Guid catalogoId,
		CancellationToken cancellationToken = default)
	{
		List<Produto> produtos = await _catalogoRepository.GetProdutosAsync(catalogoId, cancellationToken: cancellationToken);

		return produtos.Select(produto => new GetProdutoResponse(
		produto.Id,
		produto.Nome,
		produto.Descricao,
		produto.Preco,
		produto.UnidadeMedida,
		produto.Fotografia))
		.ToList();
	}
	public async Task<Result<List<GetCabazResponse>>> GetcabazesAsync(Guid catalogoId,
		CancellationToken cancellationToken = default)
	{
		List<Cabaz> cabazes = await _catalogoRepository.GetcabazesAsync(catalogoId, cancellationToken: cancellationToken);

		return cabazes.Select(cabaz => new GetCabazResponse(
		cabaz.Id,
		cabaz.Nome,
		cabaz.Descricao,
		cabaz.Preco,
		cabaz.UnidadeMedida,
		cabaz.Produtos.Select(produto=> new GetProdutoResponse(
			produto.Id,
			produto.Nome,
			produto.Descricao,
			produto.Preco,
			produto.UnidadeMedida,
			produto.Fotografia
		)).ToList(),
		cabaz.Fotografia))
		.ToList();
	}

	public async Task<Result> RemoveProdutoAsync(Guid catalogoId, Guid produtoId, CancellationToken cancellationToken)
	{
		Catalogo? catalogo = await _catalogoRepository.GetByIdAsync(catalogoId, cancellationToken);

		if (catalogo is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		Produto? produto = catalogo.Produtos
			.FirstOrDefault(s => s.Id == produtoId);

		if (produto is null)
		{
			return ProdutosErrors.ProdutoNaoExiste;
		}

		Result result = catalogo.RemoverProduto(produto.Id);

		if (result.IsFailed)
		{
			return Result.Fail(result.Errors);
		}

		await _unitOfWork.SaveChangesAsync();

		return Result.Ok();
	}
	public async Task<Result> RemoveCabazAsync(Guid catalogoId, Guid cabazId, CancellationToken cancellationToken)
	{
		Catalogo? catalogo = await _catalogoRepository.GetByIdAsync(catalogoId, cancellationToken);

		if (catalogo is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		Cabaz? cabaz = catalogo.Cabazes
			.FirstOrDefault(s => s.Id == cabazId);

		if (cabaz is null)
		{
			return CabazErrors.CabazNaoExiste;
		}

		Result result = catalogo.RemoverCabaz(cabaz.Id);

		if (result.IsFailed)
		{
			return Result.Fail(result.Errors);
		}

		await _unitOfWork.SaveChangesAsync();

		return Result.Ok();
	}

	public async Task<Result<Cabaz>> AddCabazAsync(Guid catalogoId, CreateCabazRequest cabazRequest, List<Guid> produtosId, CancellationToken cancellationToken)
	{
		Catalogo? catalogo = await _catalogoRepository.GetByIdAsync(catalogoId, cancellationToken);

		if (catalogo is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		Result<Cabaz> cabazResult = Cabaz.Create(cabazRequest.Nome,
		cabazRequest.Descricao,
		cabazRequest.Preco,
		"",
		null);

		if (cabazResult.IsFailed)
		{
			return Result.Fail(cabazResult.Errors);
		}

		var produtosDoCabaz = catalogo.Produtos
		.Where(p => produtosId.Contains(p.Id))
		.ToList();

		if (produtosDoCabaz.Count == 0)
		{
			return Result.Fail(ProdutosErrors.ProdutosNaoExistem);
		}

		var adicionarProdutoResults = produtosDoCabaz
			.Select(cabazResult.Value.AdicionarProduto)
			.ToList();

		var falhasAoAdicionar = adicionarProdutoResults.Where(r => r.IsFailed).ToList();

		if (falhasAoAdicionar.Count > 0)
		{
			var erros = falhasAoAdicionar.SelectMany(r => r.Errors).ToList();
			return Result.Fail<Cabaz>(erros);
		}

		catalogo.AdicionarCabaz(cabazResult.Value);

		await _unitOfWork.SaveChangesAsync();

		return cabazResult.Value;
	}

	public async Task<Result<Produto>> AddProdutoToCabazAsync(Guid catalogoId, Guid cabazId, Guid produtoId, CancellationToken cancellationToken)
	{
		Catalogo? catalogo = await _catalogoRepository.GetByIdAsync(catalogoId, cancellationToken);

		if (catalogo is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		Cabaz? cabazResult = catalogo.Cabazes.FirstOrDefault(cb => cb.Id == cabazId);

		if (cabazResult is null)
		{
			return Result.Fail(CabazErrors.CabazNaoExiste);
		}

		Produto? produtoDoCabaz = catalogo.Produtos
		.Where(p => p.Id == produtoId)
		.FirstOrDefault();

		if (produtoDoCabaz is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		Result<Produto> produtoAdicioando = cabazResult.AdicionarProduto(produtoDoCabaz);

		if (produtoAdicioando.IsFailed)
		{
			return Result.Fail(produtoAdicioando.Errors);
		}

		await _unitOfWork.SaveChangesAsync();

		return produtoAdicioando.Value;
	}

	public async Task<Result> UpdateprodutoAsync(Guid catalogoId,
		Guid produtoId,
		UpdateProdutoRequest updateProdutoRequest,
		CancellationToken cancellationToken = default)
	{
		Produto? produto = await _catalogoRepository.GetProdutoByIdAsync(catalogoId, produtoId, cancellationToken: cancellationToken);

		if (produto is null)
		{
			return Result.Fail(ProdutosErrors.ProdutoNaoExiste);
		}

		byte[]? fotografiaBytes = null;

		if (updateProdutoRequest.Fotografia != null && updateProdutoRequest.Fotografia.Length > 0)
		{
			using var memoryStream = new MemoryStream();
			await updateProdutoRequest.Fotografia.CopyToAsync(memoryStream, cancellationToken);
			fotografiaBytes = memoryStream.ToArray();
		}

		Result result = produto.Atualizar(
			updateProdutoRequest.Nome,
			updateProdutoRequest.Descricao,
			updateProdutoRequest.Preco,
			updateProdutoRequest.UnidadeMedida,
			fotografiaBytes);

		if (result.IsFailed)
		{
			return Result.Fail(result.Errors);
		}

		await _unitOfWork.SaveChangesAsync();

		return Result.Ok();
	}
}