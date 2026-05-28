using SistemaEmisionSegurosLafise.Application.DTOs;

namespace SistemaEmisionSegurosLafise.Application.Services.Interfaces;

public interface IPolizaService
{
    Task<PolizaResponseDto> EmitirPolizaAsync(EmitirPolizaRequestDto request);
    Task<PolizaResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<PolizaResponseDto>> GetAllAsync();
}
