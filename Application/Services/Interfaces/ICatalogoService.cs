using SistemaEmisionSegurosLafise.Application.DTOs;

namespace SistemaEmisionSegurosLafise.Application.Services.Interfaces;

public interface ICatalogoService
{
    Task<CatalogosResponseDto> GetCatalogosAsync();
}
