using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BarbersLeo.Entidades.Dtos;
using BarbersLeo.Negocio;
using BarbersLeo.Negocio.Servicios;

namespace BarbersLeo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AuthService.RolRecepcionista)]
public class EspecialidadesController : ControllerBase
{
    private readonly IEspecialidadService _especialidades;

    public EspecialidadesController(IEspecialidadService especialidades)
    {
        _especialidades = especialidades;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EspecialidadDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<EspecialidadDto>>> Get()
    {
        return Ok(await _especialidades.ListarAsync());
    }

    [HttpPost]
    [ProducesResponseType(typeof(EspecialidadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EspecialidadDto>> Post(EspecialidadCrearDto dto)
    {
        try
        {
            var creada = await _especialidades.CrearAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = creada.Id }, creada);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Put(int id, EspecialidadActualizarDto dto)
    {
        try
        {
            var actualizada = await _especialidades.ActualizarAsync(id, dto);
            if (!actualizada)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var eliminada = await _especialidades.EliminarAsync(id);
            if (!eliminada)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    private ObjectResult Conflicto(ReglaNegocioException ex)
    {
        return Conflict(new ProblemDetails
        {
            Title = "Regla de negocio",
            Detail = ex.Message,
            Status = StatusCodes.Status409Conflict
        });
    }
}
