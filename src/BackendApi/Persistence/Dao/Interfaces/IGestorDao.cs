using Domain.Gestores;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface IGestorDao
{
    Task<Gestor?> GetGestorById(Guid gestorId);
}