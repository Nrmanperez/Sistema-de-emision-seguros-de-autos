using SistemaEmisionSegurosLafise.Application.DTOs;
using SistemaEmisionSegurosLafise.Application.Services.Interfaces;
using SistemaEmisionSegurosLafise.Domain.Entities;
using SistemaEmisionSegurosLafise.Infrastructure.Repositories.Interfaces;

namespace SistemaEmisionSegurosLafise.Application.Services;

public class PolizaService : IPolizaService
{
    private readonly IPolizaRepository _polizaRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly ICoberturaRepository _coberturaRepo;

    public PolizaService(
        IPolizaRepository polizaRepo,
        IClienteRepository clienteRepo,
        ICoberturaRepository coberturaRepo)
    {
        _polizaRepo = polizaRepo;
        _clienteRepo = clienteRepo;
        _coberturaRepo = coberturaRepo;
    }
    
    public async Task<PolizaResponseDto> EmitirPolizaAsync(EmitirPolizaRequestDto request)
    {
        var cliente = await _clienteRepo.GetByIdAsync(request.ClienteId)
            ?? throw new KeyNotFoundException($"Cliente con Id {request.ClienteId} no encontrado.");
        
        if (request.CoberturaIds == null || request.CoberturaIds.Count == 0)
            throw new ArgumentException("Debe seleccionar al menos una cobertura.");

        var coberturas = (await _coberturaRepo.GetByIdsAsync(request.CoberturaIds)).ToList();

        if (coberturas.Count != request.CoberturaIds.Distinct().Count())
            throw new KeyNotFoundException("Una o más coberturas seleccionadas no existen.");
        
        var primaTotal = coberturas.Sum(c => c.MontoCobertura);
        
        var vehiculo = new Vehiculo
        {
            Placa = request.Vehiculo.Placa,
            Marca = request.Vehiculo.Marca,
            Modelo = request.Vehiculo.Modelo,
            Anio = request.Vehiculo.Anio,
            ValorComercial = request.Vehiculo.ValorComercial
        };
        
        var numeroPoliza = GenerarNumeroPoliza();
        
        var poliza = new Poliza
        {
            NumeroPoliza = numeroPoliza,
            ClienteId = cliente.Id,
            Vehiculo = vehiculo,
            FechaEmision = DateTime.UtcNow,
            SumaAsegurada = request.Vehiculo.ValorComercial,
            PrimaTotal = primaTotal,
            PolizaCoberturas = coberturas.Select(c => new PolizaCobertura
            {
                CoberturaId = c.Id
            }).ToList()
        };

        var polizaCreada = await _polizaRepo.CreateAsync(poliza);
        return MapToDto(polizaCreada, cliente, vehiculo, coberturas);
    }
    
    public async Task<PolizaResponseDto?> GetByIdAsync(int id)
    {
        var poliza = await _polizaRepo.GetByIdAsync(id);
        return poliza is null ? null : MapFromEntity(poliza);
    }
    
    public async Task<IEnumerable<PolizaResponseDto>> GetAllAsync()
    {
        var polizas = await _polizaRepo.GetAllAsync();
        return polizas.Select(MapFromEntity);
    }
    
    private static string GenerarNumeroPoliza()
    {
        var fecha = DateTime.UtcNow.ToString("yyyyMMdd");
        var sufijo = Guid.NewGuid().ToString("N")[..4].ToUpper();
        return $"POL-{fecha}-{sufijo}";
    }

    private static PolizaResponseDto MapFromEntity(Poliza p)
    {
        var clienteDto = new ClienteDto(p.Cliente.Id, p.Cliente.Nombre, p.Cliente.Identificacion, p.Cliente.Correo);
        var vehiculoDto = new VehiculoResponseDto(p.Vehiculo.Id, p.Vehiculo.Placa, p.Vehiculo.Marca, p.Vehiculo.Modelo, p.Vehiculo.Anio, p.Vehiculo.ValorComercial);
        var coberturas= p.PolizaCoberturas.Select(pc => new CoberturaDto(pc.Cobertura.Id, pc.Cobertura.Nombre, pc.Cobertura.MontoCobertura));

        return new PolizaResponseDto(p.Id, p.NumeroPoliza, clienteDto, vehiculoDto, p.FechaEmision, p.SumaAsegurada, p.PrimaTotal, coberturas);
    }

    private static PolizaResponseDto MapToDto(Poliza p, Cliente cliente, Vehiculo vehiculo, List<Cobertura> coberturas)
    {
        var clienteDto  = new ClienteDto(cliente.Id, cliente.Nombre, cliente.Identificacion, cliente.Correo);
        var vehiculoDto = new VehiculoResponseDto(vehiculo.Id, vehiculo.Placa, vehiculo.Marca, vehiculo.Modelo, vehiculo.Anio, vehiculo.ValorComercial);
        var coberturaDtos = coberturas.Select(c => new CoberturaDto(c.Id, c.Nombre, c.MontoCobertura));

        return new PolizaResponseDto(p.Id, p.NumeroPoliza, clienteDto, vehiculoDto, p.FechaEmision, p.SumaAsegurada, p.PrimaTotal, coberturaDtos);
    }
}
