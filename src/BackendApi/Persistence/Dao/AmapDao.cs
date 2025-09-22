using BackendApi.Persistence.Dao.Interfaces;
using Domain.Amaps;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class AmapDao(BackendContext context) : IAmapDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<IEnumerable<Amap>> GetAmapsAsync()
    {
        return await _context.Amaps.ToListAsync();
    }

}