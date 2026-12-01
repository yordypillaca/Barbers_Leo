using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public interface IClienteService
{
    Task<List<ClienteDto>> ListarAsync();
    Task<ClienteDto?> ObtenerPorIdAsync(int id);
    Task<ClienteDto?> ObtenerPorUsuarioAsync(int usuarioId);
    Task<bool> ActualizarPorUsuarioAsync(int usuarioId, ClientePerfilDto dto);
    Task<ClienteDto> CrearAsync(ClienteCrearDto dto);
    Task<bool> ActualizarAsync(int id, ClienteActualizarDto dto);
    Task<bool> EliminarAsync(int id);
}
