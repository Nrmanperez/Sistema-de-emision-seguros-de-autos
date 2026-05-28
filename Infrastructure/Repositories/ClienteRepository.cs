using Microsoft.EntityFrameworkCore;
using SistemaEmisionSegurosLafise.Domain.Entities;
using SistemaEmisionSegurosLafise.Infrastructure.Data;
using SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

namespace SistemaEmisionSegurosLafise.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cliente>> GetAllAsync()
        => await _context.Clientes.AsNoTracking().ToListAsync();

    public async Task<Cliente?> GetByIdAsync(int id)
        => await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
}
