using SistemaEmisionSegurosLafise.Domain.Entities;

namespace SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

public interface ICoberturaRepository
{
    Task<IEnumerable<Cobertura>> GetAllAsync();
    Task<IEnumerable<Cobertura>> GetByIdsAsync(IEnumerable<int> ids);
}
