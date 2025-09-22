using BackendApi.Services.Interfaces.UnitOfWork;

namespace BackendApi.Persistence.UnitsOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly BackendContext _context;

    public UnitOfWork(BackendContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}