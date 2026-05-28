using SistemaEmisionSegurosLafise.Domain.Entities;

namespace SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

public interface IPolizaRepository
{
    Task<IEnumerable<Poliza>> GetAllAsync();
    Task<Poliza?> GetByIdAsync(int id);
    Task<Poliza> CreateAsync(Poliza poliza);
}
