using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public interface IAuthService
{
    Task RegistrarAsync(RegistroDto dto);

    Task<TokenDto?> LoginAsync(LoginDto dto);
}
