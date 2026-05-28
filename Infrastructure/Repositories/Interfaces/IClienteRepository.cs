using SistemaEmisionSegurosLafise.Domain.Entities;

namespace SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<IEnumerable<Cliente>> GetAllAsync();
    Task<Cliente?> GetByIdAsync(int id);
}
