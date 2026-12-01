using Microsoft.EntityFrameworkCore;
using BarbersLeo.Datos.Models;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public class ServicioRepository : IServicioRepository
{
    private readonly BarbersLeoContext _context;

    public ServicioRepository(BarbersLeoContext context) => _context = context;

    public async Task<List<Servicio>> ObtenerAsync(bool soloActivos)
    {
        var consulta = _context.Servicios.AsNoTracking().AsQueryable();
        if (soloActivos)
            consulta = consulta.Where(s => s.Activo);

        return await consulta.OrderBy(s => s.Nombre).ToListAsync();
    }

    public async Task<Servicio?> ObtenerPorIdAsync(int id)
    {
        return await _context.Servicios.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<bool> ExisteNombreAsync(string nombre, int? exceptoId = null)
    {
        return await _context.Servicios.AnyAsync(s =>
            s.Nombre == nombre && (exceptoId == null || s.Id != exceptoId));
    }

    public async Task<bool> TieneCitasAsync(int id)
    {
        return await _context.Citas.AnyAsync(c => c.ServicioId == id);
    }

    public async Task AgregarAsync(Servicio servicio)
    {
        await _context.Servicios.AddAsync(servicio);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Servicio servicio)
    {
        _context.Servicios.Remove(servicio);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
