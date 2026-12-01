using AutoMapper;
using BarbersLeo.Datos.Repositorios;
using BarbersLeo.Entidades;
using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public class ServicioService : IServicioService
{
    private readonly IServicioRepository _repositorio;
    private readonly IMapper _mapper;

    public ServicioService(IServicioRepository repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    public async Task<List<ServicioDto>> ListarAsync(bool soloActivos)
    {
        var servicios = await _repositorio.ObtenerAsync(soloActivos);
        return _mapper.Map<List<ServicioDto>>(servicios);
    }

    public async Task<ServicioDto?> ObtenerPorIdAsync(int id)
    {
        var servicio = await _repositorio.ObtenerPorIdAsync(id);
        if (servicio == null)
            return null;

        return _mapper.Map<ServicioDto>(servicio);
    }

    public async Task<ServicioDto> CrearAsync(ServicioCrearDto dto)
    {
        var nombre = dto.Nombre.Trim();
        if (await _repositorio.ExisteNombreAsync(nombre))
            throw new ReglaNegocioException($"Ya existe un servicio llamado '{nombre}'.");

        var servicio = _mapper.Map<Servicio>(dto);
        servicio.Nombre = nombre;
        servicio.Descripcion = Texto(dto.Descripcion);
        await _repositorio.AgregarAsync(servicio);
        return _mapper.Map<ServicioDto>(servicio);
    }

    public async Task<bool> ActualizarAsync(int id, ServicioActualizarDto dto)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        var nombre = dto.Nombre.Trim();
        if (await _repositorio.ExisteNombreAsync(nombre, id))
            throw new ReglaNegocioException($"Ya existe un servicio llamado '{nombre}'.");

        _mapper.Map(dto, actual);
        actual.Nombre = nombre;
        actual.Descripcion = Texto(dto.Descripcion);
        await _repositorio.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (await _repositorio.TieneCitasAsync(id))
            throw new ReglaNegocioException("No se puede eliminar un servicio que ya tiene citas. Puedes desactivarlo.");

        await _repositorio.EliminarAsync(actual);
        return true;
    }

    public async Task<ServicioDto?> AsignarImagenAsync(int id, string ruta)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return null;

        actual.Imagen = ruta;
        await _repositorio.GuardarCambiosAsync();
        return _mapper.Map<ServicioDto>(actual);
    }

    private static string? Texto(string? valor)
    {
        var limpio = valor?.Trim();
        return string.IsNullOrEmpty(limpio) ? null : limpio;
    }
}
