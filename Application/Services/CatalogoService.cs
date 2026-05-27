using SistemaEmisionSegurosLafise.Application.DTOs;
using SistemaEmisionSegurosLafise.Application.Services.Interfaces;
using SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

namespace SistemaEmisionSegurosLafise.Application.Services;

public class CatalogoService : ICatalogoService
{
    private readonly IClienteRepository _clienteRepo;
    private readonly ICoberturaRepository _coberturaRepo;

    public CatalogoService(IClienteRepository clienteRepo, ICoberturaRepository coberturaRepo)
    {
        _clienteRepo = clienteRepo;
        _coberturaRepo = coberturaRepo;
    }

    public async Task<CatalogosResponseDto> GetCatalogosAsync()
    {
        var clientes = await _clienteRepo.GetAllAsync();
        var coberturas = await _coberturaRepo.GetAllAsync();

        return new CatalogosResponseDto(
            Clientes: clientes.Select(c => new ClienteDto(c.Id, c.Nombre, c.Identificacion, c.Correo)),
            Coberturas: coberturas.Select(c => new CoberturaDto(c.Id, c.Nombre, c.MontoCobertura))
        );
    }
}
