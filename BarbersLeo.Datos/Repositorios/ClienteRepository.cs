using Microsoft.EntityFrameworkCore;
using BarbersLeo.Datos.Models;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public class ClienteRepository : IClienteRepository
{
    private readonly BarbersLeoContext _context;

    public ClienteRepository(BarbersLeoContext context) => _context = context;

    public async Task<List<Cliente>> ObtenerTodosAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _context.Clientes
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int?> ObtenerIdPorUsuarioAsync(int usuarioId)
    {
        return await _context.Clientes
            .Where(c => c.UsuarioId == usuarioId)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<Cliente?> ObtenerPorUsuarioAsync(int usuarioId)
    {
        return await _context.Clientes.FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);
    }

    public async Task<bool> TieneCitasAsync(int id)
    {
        return await _context.Citas.AnyAsync(c => c.ClienteId == id);
    }

    public async Task AgregarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Cliente cliente)
    {
        if (cliente.UsuarioId != null)
        {
            var usuario = await _context.Usuarios.FirstAsync(u => u.Id == cliente.UsuarioId);
            _context.Clientes.Remove(cliente);
            _context.Usuarios.Remove(usuario);
        }
        else
        {
            _context.Clientes.Remove(cliente);
        }

        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
