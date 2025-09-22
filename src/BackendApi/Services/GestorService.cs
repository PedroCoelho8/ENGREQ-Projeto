using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Gestores;

namespace BackendApi.Services;

public class GestorService(IGestorDao gestorDao) : IGestorService
{
    private readonly IGestorDao _gestorDao = gestorDao ?? throw new ArgumentNullException(nameof(gestorDao));
    
    public async Task<Gestor?> GetGestorById(Guid gestorId)
    {
        return await _gestorDao.GetGestorById(gestorId);
    }

}