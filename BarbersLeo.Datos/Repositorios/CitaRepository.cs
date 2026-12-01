using Microsoft.EntityFrameworkCore;
using BarbersLeo.Datos.Models;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public class CitaRepository : ICitaRepository
{
    private readonly BarbersLeoContext _context;

    public CitaRepository(BarbersLeoContext context) => _context = context;

    public async Task<List<Cita>> ObtenerAsync(int? estilistaId, int? clienteId)
    {
        var consulta = _context.Citas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Estilista)
            .Include(c => c.Servicio)
            .AsQueryable();

        if (estilistaId != null)
            consulta = consulta.Where(c => c.EstilistaId == estilistaId);

        if (clienteId != null)
            consulta = consulta.Where(c => c.ClienteId == clienteId);

        return await consulta
            .OrderBy(c => c.FechaHora)
            .ToListAsync();
    }

    public async Task<List<Cita>> ObtenerEntreAsync(DateTime desde, DateTime hasta, int? estilistaId, int? clienteId)
    {
        var consulta = _context.Citas
            .AsNoTracking()
            .Where(c => c.FechaHora >= desde && c.FechaHora < hasta);

        if (estilistaId != null)
            consulta = consulta.Where(c => c.EstilistaId == estilistaId);

        if (clienteId != null)
            consulta = consulta.Where(c => c.ClienteId == clienteId);

        return await consulta.ToListAsync();
    }

    public async Task<Cita?> ObtenerPorIdAsync(int id)
    {
        return await _context.Citas
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cita?> ObtenerDetalleAsync(int id)
    {
        return await _context.Citas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Estilista)
            .Include(c => c.Servicio)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExisteClienteAsync(int clienteId)
    {
        return await _context.Clientes.AnyAsync(c => c.Id == clienteId);
    }

    public async Task<bool> HayTraslapeAsync(int estilistaId, DateTime inicio, int minutos, int? exceptoId = null)
    {
        var fin = inicio.AddMinutes(minutos);
        return await _context.Citas.AnyAsync(c =>
            c.EstilistaId == estilistaId
            && (exceptoId == null || c.Id != exceptoId)
            && c.Estado != "No asistió"
            && c.FechaHora < fin
            && c.FechaHora.AddMinutes(c.DuracionMinutos) > inicio);
    }

    public async Task AgregarAsync(Cita cita)
    {
        await _context.Citas.AddAsync(cita);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Cita cita)
    {
        _context.Citas.Remove(cita);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
