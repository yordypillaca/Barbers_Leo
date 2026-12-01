using Microsoft.EntityFrameworkCore;
using BarbersLeo.Datos.Models;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public class EstilistaRepository : IEstilistaRepository
{
    private readonly BarbersLeoContext _context;

    public EstilistaRepository(BarbersLeoContext context) => _context = context;

    public async Task<List<Estilista>> ObtenerTodosAsync()
    {
        return await _context.Estilistas
            .AsNoTracking()
            .Include(e => e.Usuario)
            .Include(e => e.Horarios)
            .OrderBy(e => e.Nombre)
            .ToListAsync();
    }

    public async Task<Estilista?> ObtenerPorIdAsync(int id)
    {
        return await _context.Estilistas
            .Include(e => e.Usuario)
            .Include(e => e.Horarios)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<int?> ObtenerIdPorUsuarioAsync(int usuarioId)
    {
        return await _context.Estilistas
            .Where(e => e.UsuarioId == usuarioId)
            .Select(e => (int?)e.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExisteAsync(int id)
    {
        return await _context.Estilistas.AnyAsync(e => e.Id == id);
    }

    public async Task<bool> TieneCitasAsync(int id)
    {
        return await _context.Citas.AnyAsync(c => c.EstilistaId == id);
    }

    public async Task<List<Horario>> ObtenerHorariosAsync(int estilistaId)
    {
        return await _context.Horarios
            .AsNoTracking()
            .Where(h => h.EstilistaId == estilistaId)
            .OrderBy(h => h.DiaSemana)
            .ToListAsync();
    }

    public async Task ReemplazarHorariosAsync(int estilistaId, List<Horario> horarios)
    {
        var estilista = await _context.Estilistas
            .Include(e => e.Horarios)
            .FirstAsync(e => e.Id == estilistaId);

        _context.Horarios.RemoveRange(estilista.Horarios);
        estilista.Horarios.Clear();
        await _context.SaveChangesAsync();

        foreach (var horario in horarios)
        {
            horario.Id = 0;
            horario.EstilistaId = estilistaId;
            estilista.Horarios.Add(horario);
        }

        await _context.SaveChangesAsync();
    }

    public async Task AgregarAsync(Estilista estilista)
    {
        await _context.Estilistas.AddAsync(estilista);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarConUsuarioAsync(Estilista estilista)
    {
        var usuario = await _context.Usuarios.FirstAsync(u => u.Id == estilista.UsuarioId);
        var horarios = await _context.Horarios.Where(h => h.EstilistaId == estilista.Id).ToListAsync();
        _context.Horarios.RemoveRange(horarios);
        _context.Estilistas.Remove(estilista);
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
