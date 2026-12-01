using Microsoft.EntityFrameworkCore;
using BarbersLeo.Datos.Models;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Repositorios;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly BarbersLeoContext _context;

    public UsuarioRepository(BarbersLeoContext context) => _context = context;

    public async Task<Usuario?> BuscarPorCorreoAsync(string correo)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo == correo);
    }

    public async Task AgregarAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
    }

    public async Task GuardarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
