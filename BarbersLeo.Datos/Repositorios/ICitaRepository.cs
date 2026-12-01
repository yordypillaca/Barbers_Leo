using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public interface ICitaRepository
{
    Task<List<Cita>> ObtenerAsync(int? estilistaId, int? clienteId);
    Task<List<Cita>> ObtenerEntreAsync(DateTime desde, DateTime hasta, int? estilistaId, int? clienteId);
    Task<Cita?> ObtenerPorIdAsync(int id);
    Task<Cita?> ObtenerDetalleAsync(int id);
    Task<bool> ExisteClienteAsync(int clienteId);
    Task<bool> HayTraslapeAsync(int estilistaId, DateTime inicio, int minutos, int? exceptoId = null);
    Task AgregarAsync(Cita cita);
    Task EliminarAsync(Cita cita);
    Task GuardarCambiosAsync();
}
