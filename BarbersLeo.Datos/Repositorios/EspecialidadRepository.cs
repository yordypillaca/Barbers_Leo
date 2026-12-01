using Microsoft.EntityFrameworkCore;
using BarbersLeo.Datos.Models;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public class EspecialidadRepository : IEspecialidadRepository
{
    private readonly BarbersLeoContext _context;

    public EspecialidadRepository(BarbersLeoContext context) => _context = context;

    public async Task<List<Especialidad>> ObtenerAsync()
    {
        return await _context.Especialidades.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();
    }

    public async Task<Especialidad?> ObtenerPorIdAsync(int id)
    {
        return await _context.Especialidades.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> ExisteNombreAsync(string nombre, int? exceptoId = null)
    {
        return await _context.Especialidades.AnyAsync(e =>
            e.Nombre == nombre && (exceptoId == null || e.Id != exceptoId));
    }

    public async Task<bool> EstaEnUsoAsync(string nombre)
    {
        return await _context.Estilistas.AnyAsync(e => e.Especialidad == nombre);
    }

    public async Task ReemplazarEnEstilistasAsync(string anterior, string nuevo)
    {
        var estilistas = await _context.Estilistas.Where(e => e.Especialidad == anterior).ToListAsync();
        foreach (var estilista in estilistas)
            estilista.Especialidad = nuevo;
    }

    public async Task AgregarAsync(Especialidad especialidad)
    {
        await _context.Especialidades.AddAsync(especialidad);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Especialidad especialidad)
    {
        _context.Especialidades.Remove(especialidad);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
