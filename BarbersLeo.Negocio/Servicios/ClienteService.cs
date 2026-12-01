using AutoMapper;
using BarbersLeo.Datos.Repositorios;
using BarbersLeo.Entidades;
using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repositorio;
    private readonly IUsuarioRepository _usuarios;
    private readonly IMapper _mapper;

    public ClienteService(IClienteRepository repositorio, IUsuarioRepository usuarios, IMapper mapper)
    {
        _repositorio = repositorio;
        _usuarios = usuarios;
        _mapper = mapper;
    }

    public async Task<List<ClienteDto>> ListarAsync()
    {
        var clientes = await _repositorio.ObtenerTodosAsync();
        return _mapper.Map<List<ClienteDto>>(clientes);
    }

    public async Task<ClienteDto?> ObtenerPorIdAsync(int id)
    {
        var cliente = await _repositorio.ObtenerPorIdAsync(id);
        if (cliente == null)
            return null;

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<ClienteDto?> ObtenerPorUsuarioAsync(int usuarioId)
    {
        var cliente = await _repositorio.ObtenerPorUsuarioAsync(usuarioId);
        if (cliente == null)
            return null;

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<bool> ActualizarPorUsuarioAsync(int usuarioId, ClientePerfilDto dto)
    {
        var actual = await _repositorio.ObtenerPorUsuarioAsync(usuarioId);
        if (actual == null)
            return false;

        var correo = dto.Correo.Trim();
        await SincronizarCorreoAsync(actual, correo);
        actual.Nombre = dto.Nombre.Trim();
        actual.Telefono = dto.Telefono.Trim();
        actual.Correo = correo;
        await _repositorio.GuardarCambiosAsync();
        return true;
    }

    public async Task<ClienteDto> CrearAsync(ClienteCrearDto dto)
    {
        var cliente = _mapper.Map<Cliente>(dto);
        cliente.Nombre = dto.Nombre.Trim();
        cliente.Correo = dto.Correo.Trim();
        await _repositorio.AgregarAsync(cliente);
        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<bool> ActualizarAsync(int id, ClienteActualizarDto dto)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        var correo = dto.Correo.Trim();

        await SincronizarCorreoAsync(actual, correo);
        _mapper.Map(dto, actual);
        actual.Nombre = dto.Nombre.Trim();
        actual.Correo = correo;
        await _repositorio.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var actual = await _repositorio.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (await _repositorio.TieneCitasAsync(id))
            throw new ReglaNegocioException("No se puede eliminar un cliente que tiene citas registradas.");

        await _repositorio.EliminarAsync(actual);
        return true;
    }

    private async Task SincronizarCorreoAsync(Cliente actual, string correo)
    {
        if (actual.UsuarioId == null || actual.Correo == correo)
            return;

        if (await _usuarios.BuscarPorCorreoAsync(correo) != null)
            throw new ReglaNegocioException($"Ya existe un usuario con el correo '{correo}'.");

        var usuario = await _usuarios.BuscarPorCorreoAsync(actual.Correo);
        if (usuario != null)
            usuario.Correo = correo;
    }
}
