using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public interface IServicioRepository
{
    Task<List<Servicio>> ObtenerAsync(bool soloActivos);
    Task<Servicio?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteNombreAsync(string nombre, int? exceptoId = null);
    Task<bool> TieneCitasAsync(int id);
    Task AgregarAsync(Servicio servicio);
    Task EliminarAsync(Servicio servicio);
    Task GuardarCambiosAsync();
}
