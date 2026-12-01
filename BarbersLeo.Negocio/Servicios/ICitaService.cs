using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public interface ICitaService
{
    Task<List<CitaDto>> ListarAsync(int usuarioId, string rol);
    Task<List<ResumenDiaDto>> ResumenAsync(int usuarioId, string rol, DateOnly desde, DateOnly hasta);
    Task<CitaDto?> ObtenerPorIdAsync(int id);
    Task<CitaDto> CrearAsync(CitaCrearDto dto, int usuarioId, string rol);
    Task<bool> ActualizarAsync(int id, CitaActualizarDto dto, int usuarioId, string rol);
    Task<bool> EliminarAsync(int id, int usuarioId, string rol);
    Task<bool> AtenderAsync(int id, int usuarioId);
    Task<bool> NoAsistioAsync(int id, int usuarioId, string rol);
    Task<bool> PagarAsync(int id);
}
