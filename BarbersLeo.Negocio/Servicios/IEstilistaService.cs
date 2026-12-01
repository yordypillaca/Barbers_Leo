using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public interface IEstilistaService
{
    Task<List<EstilistaDto>> ListarAsync();
    Task<EstilistaDto?> ObtenerPorIdAsync(int id);
    Task<EstilistaDto> CrearAsync(EstilistaCrearDto dto);
    Task<bool> ActualizarAsync(int id, EstilistaActualizarDto dto);
    Task<bool> EliminarAsync(int id);
    Task<EstilistaDto?> AsignarImagenAsync(int id, string ruta);
}
