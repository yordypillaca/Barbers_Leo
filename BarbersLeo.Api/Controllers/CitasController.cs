using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BarbersLeo.Entidades.Dtos;
using BarbersLeo.Negocio;
using BarbersLeo.Negocio.Servicios;

namespace BarbersLeo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CitasController : ControllerBase
{
    private readonly ICitaService _citas;

    public CitasController(ICitaService citas) => _citas = citas;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CitaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<CitaDto>>> Get()
    {
        var datos = await _citas.ListarAsync(UsuarioId(), Rol());
        return Ok(datos);
    }

    [HttpGet("resumen")]
    [ProducesResponseType(typeof(IEnumerable<ResumenDiaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<ResumenDiaDto>>> Resumen(DateOnly? desde, DateOnly? hasta)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var inicio = desde ?? hoy.AddDays(-3);
        var fin = hasta ?? hoy.AddDays(4);

        if (inicio > fin)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Rango no válido",
                Detail = "La fecha inicial no puede ser posterior a la final.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (fin.DayNumber - inicio.DayNumber > 30)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Rango no válido",
                Detail = "El resumen acepta como máximo 31 días.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var datos = await _citas.ResumenAsync(UsuarioId(), Rol(), inicio, fin);
        return Ok(datos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CitaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CitaDto>> GetById(int id)
    {
        var dato = await _citas.ObtenerPorIdAsync(id);
        if (dato == null)
            return NotFound();

        return Ok(dato);
    }

    [Authorize(Roles = AuthService.RolRecepcionista + "," + AuthService.RolCliente)]
    [HttpPost]
    [ProducesResponseType(typeof(CitaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CitaDto>> Post(CitaCrearDto dto)
    {
        try
        {
            var creada = await _citas.CrearAsync(dto, UsuarioId(), Rol());
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista + "," + AuthService.RolCliente)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Put(int id, CitaActualizarDto dto)
    {
        try
        {
            var actualizada = await _citas.ActualizarAsync(id, dto, UsuarioId(), Rol());
            if (!actualizada)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista + "," + AuthService.RolCliente)]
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
            var eliminada = await _citas.EliminarAsync(id, UsuarioId(), Rol());
            if (!eliminada)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolEstilista)]
    [HttpPost("{id:int}/atender")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atender(int id)
    {
        try
        {
            var atendida = await _citas.AtenderAsync(id, UsuarioId());
            if (!atendida)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista + "," + AuthService.RolEstilista)]
    [HttpPost("{id:int}/no-asistio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> NoAsistio(int id)
    {
        try
        {
            var marcada = await _citas.NoAsistioAsync(id, UsuarioId(), Rol());
            if (!marcada)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    [Authorize(Roles = AuthService.RolRecepcionista)]
    [HttpPost("{id:int}/pagar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Pagar(int id)
    {
        try
        {
            var pagada = await _citas.PagarAsync(id);
            if (!pagada)
                return NotFound();

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflicto(ex);
        }
    }

    private int UsuarioId()
    {
        var valor = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return int.Parse(valor!);
    }

    private string Rol()
    {
        return User.FindFirstValue("rol") ?? string.Empty;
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
