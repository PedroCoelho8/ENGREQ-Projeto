using BackendApi.Persistence.Dao.Interfaces;
using Domain.Gestores;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class GestorDao(BackendContext context) : IGestorDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));
    
    public async Task<Gestor?> GetGestorById(Guid gestorId)
    {
        return await _context.Gestores
            .FirstOrDefaultAsync(o => o.Id == gestorId);
    }
}