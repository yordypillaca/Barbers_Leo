using AutoMapper;
using BarbersLeo.Datos.Repositorios;
using BarbersLeo.Entidades;
using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public class EstilistaService : IEstilistaService
{
    private readonly IEstilistaRepository _estilistas;
    private readonly IUsuarioRepository _usuarios;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IMapper _mapper;

    public EstilistaService(IEstilistaRepository estilistas, IUsuarioRepository usuarios, IEspecialidadRepository especialidades, IMapper mapper)
    {
        _estilistas = estilistas;
        _usuarios = usuarios;
        _especialidades = especialidades;
        _mapper = mapper;
    }

    public async Task<List<EstilistaDto>> ListarAsync()
    {
        var estilistas = await _estilistas.ObtenerTodosAsync();
        return _mapper.Map<List<EstilistaDto>>(estilistas);
    }

    public async Task<EstilistaDto?> ObtenerPorIdAsync(int id)
    {
        var estilista = await _estilistas.ObtenerPorIdAsync(id);
        if (estilista == null)
            return null;

        return _mapper.Map<EstilistaDto>(estilista);
    }

    public async Task<EstilistaDto> CrearAsync(EstilistaCrearDto dto)
    {
        var horarios = PrepararHorarios(dto.Horarios);
        var correo = dto.Correo.Trim();
        var especialidad = await ExigirEspecialidadAsync(dto.Especialidad);

        if (await _usuarios.BuscarPorCorreoAsync(correo) != null)
            throw new ReglaNegocioException($"Ya existe un usuario con el correo '{correo}'.");

        var usuario = new Usuario
        {
            Correo = correo,
            ClaveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave),
            Rol = AuthService.RolEstilista
        };

        await _usuarios.AgregarAsync(usuario);
        await _usuarios.GuardarAsync();

        var estilista = new Estilista
        {
            Nombre = dto.Nombre.Trim(),
            Especialidad = especialidad,
            UsuarioId = usuario.Id,
            Horarios = horarios
        };

        await _estilistas.AgregarAsync(estilista);

        var guardado = await _estilistas.ObtenerPorIdAsync(estilista.Id);
        return _mapper.Map<EstilistaDto>(guardado!);
    }

    public async Task<bool> ActualizarAsync(int id, EstilistaActualizarDto dto)
    {
        var actual = await _estilistas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        var horarios = PrepararHorarios(dto.Horarios);
        var especialidad = await ExigirEspecialidadAsync(dto.Especialidad);
        _mapper.Map(dto, actual);
        actual.Nombre = dto.Nombre.Trim();
        actual.Especialidad = especialidad;
        await _estilistas.GuardarCambiosAsync();
        await _estilistas.ReemplazarHorariosAsync(actual.Id, horarios);
        return true;
    }

    public async Task<EstilistaDto?> AsignarImagenAsync(int id, string ruta)
    {
        var actual = await _estilistas.ObtenerPorIdAsync(id);
        if (actual == null)
            return null;

        actual.Imagen = ruta;
        await _estilistas.GuardarCambiosAsync();
        return _mapper.Map<EstilistaDto>(actual);
    }

    private static List<Horario> PrepararHorarios(List<HorarioDto> horarios)
    {
        if (horarios.Count == 0)
            throw new ReglaNegocioException("El estilista debe tener al menos un día de atención.");

        if (horarios.Select(h => h.DiaSemana).Distinct().Count() != horarios.Count)
            throw new ReglaNegocioException("No se puede repetir el mismo día en el horario.");

        foreach (var horario in horarios)
        {
            if (horario.DiaSemana < 1 || horario.DiaSemana > 7)
                throw new ReglaNegocioException("El día del horario no es válido.");

            if (horario.HoraInicio >= horario.HoraFin)
                throw new ReglaNegocioException("La hora de inicio debe ser anterior a la de fin.");
        }

        return horarios.Select(h => new Horario
        {
            DiaSemana = h.DiaSemana,
            HoraInicio = h.HoraInicio,
            HoraFin = h.HoraFin
        }).ToList();
    }

    private async Task<string> ExigirEspecialidadAsync(string nombre)
    {
        var especialidad = nombre.Trim();
        if (!await _especialidades.ExisteNombreAsync(especialidad))
            throw new ReglaNegocioException("La especialidad indicada no está registrada.");

        return especialidad;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var actual = await _estilistas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (await _estilistas.TieneCitasAsync(id))
            throw new ReglaNegocioException("No se puede eliminar un estilista que tiene citas registradas.");

        await _estilistas.EliminarConUsuarioAsync(actual);
        return true;
    }
}
