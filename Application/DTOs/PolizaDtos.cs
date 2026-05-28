namespace SistemaEmisionSegurosLafise.Application.DTOs;

public record ClienteDto(int Id, string Nombre, string Identificacion, string Correo);
public record CoberturaDto(int Id, string Nombre, decimal MontoCobertura);

public record CatalogosResponseDto(
    IEnumerable<ClienteDto> Clientes,
    IEnumerable<CoberturaDto> Coberturas
);

public record VehiculoDto(string Placa, string Marca, string Modelo, int Anio, decimal ValorComercial);

public record EmitirPolizaRequestDto(
    int ClienteId,
    VehiculoDto Vehiculo,
    List<int> CoberturaIds
);

public record VehiculoResponseDto(int Id, string Placa, string Marca, string Modelo, int Anio, decimal ValorComercial);

public record PolizaResponseDto(
    int Id,
    string NumeroPoliza,
    ClienteDto Cliente,
    VehiculoResponseDto Vehiculo,
    DateTime FechaEmision,
    decimal SumaAsegurada,
    decimal PrimaTotal,
    IEnumerable<CoberturaDto> Coberturas
);
