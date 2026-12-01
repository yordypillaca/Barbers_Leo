using AutoMapper;
using BarbersLeo.Datos.Repositorios;
using BarbersLeo.Entidades;
using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public class EspecialidadService : IEspecialidadService
{
    private readonly IEspecialidadRepository _repositorio;
    private readonly IMapper _mapper;

    public EspecialidadService(IEspecialidadRepository repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    public async Task<List<EspecialidadDto>> ListarAsync()
    {
        var lista = await _repositorio.ObtenerAsync();
        return _mapper.Map<List<EspecialidadDto>>(lista);
    }

    public async Task<EspecialidadDto> CrearAsync(EspecialidadCrearDto dto)
    {
        var nombre = dto.Nombre.Trim();
        if (await _repositorio.ExisteNombreAsync(nombre))
            throw new ReglaNegocioException($"Ya existe la especialidad '{nombre}'.");

        var especialidad = new Especialidad { Nombre = nombre };
        await _repositorio.AgregarAsync(especialidad);
        return _mapper.Map<EspecialidadDto>(especialidad);
    }

    public async Task<bool> ActualizarAsync(int id, EspecialidadActualizarDto dto)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        var nombre = dto.Nombre.Trim();
        if (await _repositorio.ExisteNombreAsync(nombre, id))
            throw new ReglaNegocioException($"Ya existe la especialidad '{nombre}'.");

        if (actual.Nombre != nombre)
            await _repositorio.ReemplazarEnEstilistasAsync(actual.Nombre, nombre);

        actual.Nombre = nombre;
        await _repositorio.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (await _repositorio.EstaEnUsoAsync(actual.Nombre))
            throw new ReglaNegocioException("No se puede eliminar una especialidad que ya tiene estilistas.");

        await _repositorio.EliminarAsync(actual);
        return true;
    }
}
