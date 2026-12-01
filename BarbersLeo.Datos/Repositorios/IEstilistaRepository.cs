using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public interface IEstilistaRepository
{
    Task<List<Estilista>> ObtenerTodosAsync();
    Task<Estilista?> ObtenerPorIdAsync(int id);
    Task<int?> ObtenerIdPorUsuarioAsync(int usuarioId);
    Task<bool> ExisteAsync(int id);
    Task<bool> TieneCitasAsync(int id);
    Task<List<Horario>> ObtenerHorariosAsync(int estilistaId);
    Task ReemplazarHorariosAsync(int estilistaId, List<Horario> horarios);
    Task AgregarAsync(Estilista estilista);
    Task EliminarConUsuarioAsync(Estilista estilista);
    Task GuardarCambiosAsync();
}
