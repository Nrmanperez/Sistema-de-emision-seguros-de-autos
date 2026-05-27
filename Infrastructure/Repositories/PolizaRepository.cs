using Microsoft.EntityFrameworkCore;
using SistemaEmisionSegurosLafise.Domain.Entities;
using SistemaEmisionSegurosLafise.Infrastructure.Data;
using SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

namespace SistemaEmisionSegurosLafise.Infrastructure.Repositories;

public class PolizaRepository : IPolizaRepository
{
    private readonly AppDbContext _context;

    public PolizaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Poliza>> GetAllAsync()
        => await _context.Polizas
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.Vehiculo)
            .Include(p => p.PolizaCoberturas)
                .ThenInclude(pc => pc.Cobertura)
            .OrderByDescending(p => p.FechaEmision)
            .ToListAsync();

    public async Task<Poliza?> GetByIdAsync(int id)
        => await _context.Polizas
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.Vehiculo)
            .Include(p => p.PolizaCoberturas)
                .ThenInclude(pc => pc.Cobertura)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Poliza> CreateAsync(Poliza poliza)
    {
        _context.Polizas.Add(poliza);
        await _context.SaveChangesAsync();
        return poliza;
    }
}
