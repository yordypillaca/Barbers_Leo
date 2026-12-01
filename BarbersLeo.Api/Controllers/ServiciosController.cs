using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BarbersLeo.Entidades.Dtos;
using BarbersLeo.Negocio;
using BarbersLeo.Negocio.Servicios;

namespace BarbersLeo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ServiciosController : ControllerBase
{
    private readonly IServicioService _servicios;
    private readonly IWebHostEnvironment _entorno;

    public ServiciosController(IServicioService servicios, IWebHostEnvironment entorno)
    {
        _servicios = servicios;
        _entorno = entorno;
    }

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ServicioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ServicioDto>>> Get()
    {
        var soloActivos = !User.IsInRole(AuthService.RolRecepcionista);
        var datos = await _servicios.ListarAsync(soloActivos);
        return Ok(datos);
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
    [HttpPost]
    [ProducesResponseType(typeof(ServicioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServicioDto>> Post(ServicioCrearDto dto)
    {
        try
        {
            var creado = await _servicios.CrearAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = creado.Id }, creado);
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
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Put(int id, ServicioActualizarDto dto)
    {
        try
        {
            var actualizado = await _servicios.ActualizarAsync(id, dto);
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
    [ProducesResponseType(typeof(ServicioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServicioDto>> Imagen(int id, IFormFile archivo)
    {
        try
        {
            var ruta = await ArchivoImagen.GuardarAsync(archivo, _entorno);
            var actualizado = await _servicios.AsignarImagenAsync(id, ruta);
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
            var eliminado = await _servicios.EliminarAsync(id);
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
