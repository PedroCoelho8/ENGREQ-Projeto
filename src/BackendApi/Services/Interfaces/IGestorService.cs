using Domain.Gestores;

namespace BackendApi.Services.Interfaces;

public interface IGestorService
{
    Task<Gestor?> GetGestorById(Guid gestorId);
}