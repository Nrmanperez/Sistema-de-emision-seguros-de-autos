using Microsoft.EntityFrameworkCore;
using SistemaEmisionSegurosLafise.Domain.Entities;
using SistemaEmisionSegurosLafise.Infrastructure.Data;
using SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

namespace SistemaEmisionSegurosLafise.Infrastructure.Repositories;

public class CoberturaRepository : ICoberturaRepository
{
    private readonly AppDbContext _context;

    public CoberturaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cobertura>> GetAllAsync()
        => await _context.Coberturas.AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Cobertura>> GetByIdsAsync(IEnumerable<int> ids)
        => await _context.Coberturas
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .ToListAsync();
}
