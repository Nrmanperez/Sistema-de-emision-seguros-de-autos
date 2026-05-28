using Microsoft.AspNetCore.Mvc;
using SistemaEmisionSegurosLafise.Application.DTOs;
using SistemaEmisionSegurosLafise.Application.Services.Interfaces;

namespace SistemaEmisionSegurosLafise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PolizasController : ControllerBase
{
    private readonly IPolizaService _polizaService;

    public PolizasController(IPolizaService polizaService)
    {
        _polizaService = polizaService;
    }

    /// <summary>
    /// Lista todas las emisiones de pólizas realizadas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PolizaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var polizas = await _polizaService.GetAllAsync();
        return Ok(polizas);
    }

    /// <summary>
    /// Obtiene el detalle de una póliza por su Id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PolizaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var poliza = await _polizaService.GetByIdAsync(id);
        if (poliza is null)
            return NotFound(new { message = $"Póliza con Id {id} no encontrada." });

        return Ok(poliza);
    }

    /// <summary>
    /// Emite una nueva póliza de seguro de auto.
    /// </summary>
    /// <remarks>
    /// La PrimaTotal es calculada en el servidor como la suma de los montos de las coberturas seleccionadas.
    /// </remarks>
    [HttpPost("emitir")]
    [ProducesResponseType(typeof(PolizaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Emitir([FromBody] EmitirPolizaRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var poliza = await _polizaService.EmitirPolizaAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = poliza.Id }, poliza);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
