using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public interface IEspecialidadService
{
    Task<List<EspecialidadDto>> ListarAsync();
    Task<EspecialidadDto> CrearAsync(EspecialidadCrearDto dto);
    Task<bool> ActualizarAsync(int id, EspecialidadActualizarDto dto);
    Task<bool> EliminarAsync(int id);
}
