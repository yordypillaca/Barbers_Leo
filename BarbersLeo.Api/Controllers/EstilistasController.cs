using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BarbersLeo.Entidades.Dtos;
using BarbersLeo.Negocio;
using BarbersLeo.Negocio.Servicios;

namespace BarbersLeo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstilistasController : ControllerBase
{
    private readonly IEstilistaService _estilistas;
    private readonly IWebHostEnvironment _entorno;

    public EstilistasController(IEstilistaService estilistas, IWebHostEnvironment entorno)
    {
        _estilistas = estilistas;
        _entorno = entorno;
    }

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EstilistaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EstilistaDto>>> Get()
    {
        var datos = await _estilistas.ListarAsync();
        return Ok(datos);
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EstilistaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EstilistaDto>> GetById(int id)
    {
        var dato = await _estilistas.ObtenerPorIdAsync(id);
        if (dato == null)
            return NotFound();

        return Ok(dato);
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
    [HttpPost]
    [ProducesResponseType(typeof(EstilistaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EstilistaDto>> Post(EstilistaCrearDto dto)
    {
        try
        {
            var creado = await _estilistas.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, EstilistaActualizarDto dto)
    {
        try
        {
            var actualizado = await _estilistas.ActualizarAsync(id, dto);
            if (!actualizado)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
    [HttpPost("{id:int}/imagen")]
    [RequestSizeLimit(2_200_000)]
    [ProducesResponseType(typeof(EstilistaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EstilistaDto>> Imagen(int id, IFormFile archivo)
    {
        try
        {
            var ruta = await ArchivoImagen.GuardarAsync(archivo, _entorno);
            var actualizado = await _estilistas.AsignarImagenAsync(id, ruta);
            if (actualizado == null)
                return NotFound();

            return Ok(actualizado);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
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
            var eliminado = await _estilistas.EliminarAsync(id);
            if (!eliminado)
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
