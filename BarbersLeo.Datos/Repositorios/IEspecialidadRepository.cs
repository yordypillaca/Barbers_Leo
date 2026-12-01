using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public interface IEspecialidadRepository
{
    Task<List<Especialidad>> ObtenerAsync();
    Task<Especialidad?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteNombreAsync(string nombre, int? exceptoId = null);
    Task<bool> EstaEnUsoAsync(string nombre);
    Task ReemplazarEnEstilistasAsync(string anterior, string nuevo);
    Task AgregarAsync(Especialidad especialidad);
    Task EliminarAsync(Especialidad especialidad);
    Task GuardarCambiosAsync();
}
