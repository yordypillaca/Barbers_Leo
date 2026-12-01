using AutoMapper;
using BarbersLeo.Datos.Repositorios;
using BarbersLeo.Entidades;
using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio.Servicios;

public class CitaService : ICitaService
{
    public const string EstadoReservada = "Reservada";
    public const string EstadoAtendida = "Atendida";
    public const string EstadoNoAsistio = "No asistió";
    public const string PagoPendiente = "Pendiente";
    public const string PagoPagado = "Pagado";

    private readonly ICitaRepository _citas;
    private readonly IEstilistaRepository _estilistas;
    private readonly IClienteRepository _clientes;
    private readonly IServicioRepository _servicios;
    private readonly IMapper _mapper;

    public CitaService(
        ICitaRepository citas,
        IEstilistaRepository estilistas,
        IClienteRepository clientes,
        IServicioRepository servicios,
        IMapper mapper)
    {
        _citas = citas;
        _estilistas = estilistas;
        _clientes = clientes;
        _servicios = servicios;
        _mapper = mapper;
    }

    public async Task<List<CitaDto>> ListarAsync(int usuarioId, string rol)
    {
        var estilistaId = await EstilistaDelUsuarioAsync(usuarioId, rol);
        var clienteId = await ClienteDelUsuarioAsync(usuarioId, rol);
        if (rol == AuthService.RolEstilista && estilistaId == null)
            return [];
        if (rol == AuthService.RolCliente && clienteId == null)
            return [];

        var citas = await _citas.ObtenerAsync(estilistaId, clienteId);
        return _mapper.Map<List<CitaDto>>(citas);
    }

    public async Task<List<ResumenDiaDto>> ResumenAsync(int usuarioId, string rol, DateOnly desde, DateOnly hasta)
    {
        var estilistaId = await EstilistaDelUsuarioAsync(usuarioId, rol);
        var clienteId = await ClienteDelUsuarioAsync(usuarioId, rol);
        if (rol == AuthService.RolEstilista && estilistaId == null)
            return DiasVacios(desde, hasta);
        if (rol == AuthService.RolCliente && clienteId == null)
            return DiasVacios(desde, hasta);

        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var citas = await _citas.ObtenerEntreAsync(inicio, fin, estilistaId, clienteId);

        var dias = new List<ResumenDiaDto>();
        for (var dia = desde; dia <= hasta; dia = dia.AddDays(1))
        {
            var delDia = citas.Where(c => DateOnly.FromDateTime(c.FechaHora) == dia).ToList();
            dias.Add(new ResumenDiaDto
            {
                Fecha = dia,
                Cantidad = delDia.Count,
                Cobrado = delDia.Where(c => c.Pago == PagoPagado).Sum(c => c.Precio)
            });
        }

        return dias;
    }

    public async Task<CitaDto?> ObtenerPorIdAsync(int id)
    {
        var cita = await _citas.ObtenerDetalleAsync(id);
        if (cita == null)
            return null;

        return _mapper.Map<CitaDto>(cita);
    }

    public async Task<CitaDto> CrearAsync(CitaCrearDto dto, int usuarioId, string rol)
    {
        dto.ClienteId = await ClienteDeLaCitaAsync(dto.ClienteId, usuarioId, rol);
        await ValidarReferenciasAsync(dto.ClienteId, dto.EstilistaId);
        var servicio = await TomarServicioAsync(dto.ServicioId);
        await ValidarCupoAsync(dto.EstilistaId, dto.FechaHora, servicio.DuracionMinutos, null);

        var cita = _mapper.Map<Cita>(dto);
        cita.Precio = servicio.Precio;
        cita.DuracionMinutos = servicio.DuracionMinutos;
        cita.Estado = EstadoReservada;
        cita.Pago = PagoPendiente;
        await _citas.AgregarAsync(cita);

        var guardada = await _citas.ObtenerDetalleAsync(cita.Id);
        return _mapper.Map<CitaDto>(guardada!);
    }

    public async Task<bool> ActualizarAsync(int id, CitaActualizarDto dto, int usuarioId, string rol)
    {
        var actual = await _citas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        await ExigirPropiaAsync(actual, usuarioId, rol);
        ExigirEditable(actual);
        dto.ClienteId = await ClienteDeLaCitaAsync(dto.ClienteId, usuarioId, rol);
        await ValidarReferenciasAsync(dto.ClienteId, dto.EstilistaId);
        var servicio = await TomarServicioAsync(dto.ServicioId);
        await ValidarCupoAsync(dto.EstilistaId, dto.FechaHora, servicio.DuracionMinutos, id);

        _mapper.Map(dto, actual);
        actual.Precio = servicio.Precio;
        actual.DuracionMinutos = servicio.DuracionMinutos;
        await _citas.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id, int usuarioId, string rol)
    {
        var actual = await _citas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        await ExigirPropiaAsync(actual, usuarioId, rol);
        ExigirEditable(actual);
        await _citas.EliminarAsync(actual);
        return true;
    }

    public async Task<bool> AtenderAsync(int id, int usuarioId)
    {
        var actual = await _citas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (actual.Estado != EstadoReservada)
            throw new ReglaNegocioException("Solo una cita reservada se puede atender.");

        var estilistaId = await _estilistas.ObtenerIdPorUsuarioAsync(usuarioId);
        if (estilistaId != actual.EstilistaId)
            throw new ReglaNegocioException("Solo el estilista asignado puede atender la cita.");

        actual.Estado = EstadoAtendida;
        await _citas.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> NoAsistioAsync(int id, int usuarioId, string rol)
    {
        var actual = await _citas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (actual.Estado != EstadoReservada)
            throw new ReglaNegocioException("Solo una cita reservada se puede marcar como no asistida.");

        if (actual.Pago == PagoPagado)
            throw new ReglaNegocioException("Una cita pagada no se marca como no asistida.");

        if (actual.FechaHora > DateTime.Now)
            throw new ReglaNegocioException("La hora de la cita todavía no pasa.");

        if (rol == AuthService.RolEstilista)
        {
            var estilistaId = await _estilistas.ObtenerIdPorUsuarioAsync(usuarioId);
            if (estilistaId != actual.EstilistaId)
                throw new ReglaNegocioException("Solo el estilista asignado puede marcar la inasistencia.");
        }
        else if (rol != AuthService.RolRecepcionista)
        {
            throw new ReglaNegocioException("No puedes marcar esta cita.");
        }

        actual.Estado = EstadoNoAsistio;
        await _citas.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> PagarAsync(int id)
    {
        var actual = await _citas.ObtenerPorIdAsync(id);
        if (actual == null)
            return false;

        if (actual.Pago == PagoPagado)
            throw new ReglaNegocioException("La cita ya está pagada.");

        if (actual.Estado == EstadoNoAsistio)
            throw new ReglaNegocioException("Una cita no asistida no se cobra.");

        actual.Pago = PagoPagado;
        await _citas.GuardarCambiosAsync();
        return true;
    }

    private async Task<int?> ClienteDelUsuarioAsync(int usuarioId, string rol)
    {
        if (rol != AuthService.RolCliente)
            return null;

        return await _clientes.ObtenerIdPorUsuarioAsync(usuarioId);
    }

    private async Task<int> ClienteDeLaCitaAsync(int clienteId, int usuarioId, string rol)
    {
        if (rol != AuthService.RolCliente)
            return clienteId;

        var propio = await _clientes.ObtenerIdPorUsuarioAsync(usuarioId);
        if (propio == null)
            throw new ReglaNegocioException("El usuario no tiene un cliente asociado.");

        return propio.Value;
    }

    private async Task ExigirPropiaAsync(Cita cita, int usuarioId, string rol)
    {
        if (rol != AuthService.RolCliente)
            return;

        var propio = await _clientes.ObtenerIdPorUsuarioAsync(usuarioId);
        if (propio != cita.ClienteId)
            throw new ReglaNegocioException("Solo puedes modificar tus citas.");
    }

    private async Task<int?> EstilistaDelUsuarioAsync(int usuarioId, string rol)
    {
        if (rol != AuthService.RolEstilista)
            return null;

        return await _estilistas.ObtenerIdPorUsuarioAsync(usuarioId);
    }

    private async Task ValidarReferenciasAsync(int clienteId, int estilistaId)
    {
        if (!await _citas.ExisteClienteAsync(clienteId))
            throw new ReglaNegocioException("El cliente indicado no existe.");

        if (!await _estilistas.ExisteAsync(estilistaId))
            throw new ReglaNegocioException("El estilista indicado no existe.");
    }

    private async Task<Servicio> TomarServicioAsync(int servicioId)
    {
        var servicio = await _servicios.ObtenerPorIdAsync(servicioId);
        if (servicio == null || !servicio.Activo)
            throw new ReglaNegocioException("El servicio indicado no está disponible.");

        return servicio;
    }

    private async Task ValidarCupoAsync(int estilistaId, DateTime fechaHora, int minutos, int? exceptoId)
    {
        var dia = fechaHora.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)fechaHora.DayOfWeek;
        var inicio = TimeOnly.FromDateTime(fechaHora);
        var fin = inicio.Add(TimeSpan.FromMinutes(minutos));
        var horarios = await _estilistas.ObtenerHorariosAsync(estilistaId);
        var cabe = horarios.Any(h =>
            h.DiaSemana == dia && inicio >= h.HoraInicio && fin <= h.HoraFin && fin > inicio);

        if (!cabe)
            throw new ReglaNegocioException("La cita queda fuera del horario del estilista.");

        if (await _citas.HayTraslapeAsync(estilistaId, fechaHora, minutos, exceptoId))
            throw new ReglaNegocioException("El estilista ya tiene una cita en ese horario.");
    }

    private static void ExigirEditable(Cita cita)
    {
        if (cita.Estado == EstadoAtendida)
            throw new ReglaNegocioException("Una cita atendida no se modifica ni se elimina.");

        if (cita.Estado == EstadoNoAsistio)
            throw new ReglaNegocioException("Una cita no asistida no se modifica ni se elimina.");

        if (cita.Pago == PagoPagado)
            throw new ReglaNegocioException("Una cita pagada no se modifica ni se elimina.");
    }

    private static List<ResumenDiaDto> DiasVacios(DateOnly desde, DateOnly hasta)
    {
        var dias = new List<ResumenDiaDto>();
        for (var dia = desde; dia <= hasta; dia = dia.AddDays(1))
        {
            dias.Add(new ResumenDiaDto { Fecha = dia });
        }

        return dias;
    }
}
