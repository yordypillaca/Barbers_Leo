using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public interface IClienteRepository
{
    Task<List<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<int?> ObtenerIdPorUsuarioAsync(int usuarioId);
    Task<Cliente?> ObtenerPorUsuarioAsync(int usuarioId);
    Task<bool> TieneCitasAsync(int id);
    Task AgregarAsync(Cliente cliente);
    Task EliminarAsync(Cliente cliente);
    Task GuardarCambiosAsync();
}
