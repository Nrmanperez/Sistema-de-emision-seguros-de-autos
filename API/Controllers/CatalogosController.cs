using Microsoft.AspNetCore.Mvc;
using SistemaEmisionSegurosLafise.Application.DTOs;
using SistemaEmisionSegurosLafise.Application.Services.Interfaces;

namespace SistemaEmisionSegurosLafise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CatalogosController : ControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public CatalogosController(ICatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    /// <summary>
    /// Obtiene la lista de clientes y tipos de coberturas disponibles.
    /// </summary>
    /// <returns>Catálogo con clientes y coberturas.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(CatalogosResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCatalogos()
    {
        var result = await _catalogoService.GetCatalogosAsync();
        return Ok(result);
    }
}
