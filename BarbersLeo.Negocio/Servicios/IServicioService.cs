using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public interface IServicioService
{
    Task<List<ServicioDto>> ListarAsync(bool soloActivos);
    Task<ServicioDto?> ObtenerPorIdAsync(int id);
    Task<ServicioDto> CrearAsync(ServicioCrearDto dto);
    Task<bool> ActualizarAsync(int id, ServicioActualizarDto dto);
    Task<bool> EliminarAsync(int id);
    Task<ServicioDto?> AsignarImagenAsync(int id, string ruta);
}
