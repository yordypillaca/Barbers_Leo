using AutoMapper;
using BarbersLeo.Entidades;
using BarbersLeo.Entidades.Dtos;

namespace BarbersLeo.Negocio;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Cliente, ClienteDto>();
        CreateMap<ClienteCrearDto, Cliente>();
        CreateMap<ClienteActualizarDto, Cliente>();

        CreateMap<Horario, HorarioDto>();
        CreateMap<Especialidad, EspecialidadDto>();
        CreateMap<Servicio, ServicioDto>();
        CreateMap<ServicioCrearDto, Servicio>();
        CreateMap<ServicioActualizarDto, Servicio>();

        CreateMap<Estilista, EstilistaDto>()
            .ForMember(d => d.Correo, o => o.MapFrom(s => s.Usuario.Correo))
            .ForMember(d => d.Horarios, o => o.MapFrom(s => s.Horarios.OrderBy(h => h.DiaSemana)));

        CreateMap<EstilistaActualizarDto, Estilista>()
            .ForMember(d => d.Horarios, o => o.Ignore());

        CreateMap<Cita, CitaDto>()
            .ForMember(d => d.ClienteNombre, o => o.MapFrom(s => s.Cliente.Nombre))
            .ForMember(d => d.EstilistaNombre, o => o.MapFrom(s => s.Estilista.Nombre))
            .ForMember(d => d.Servicio, o => o.MapFrom(s => s.Servicio.Nombre));

        CreateMap<CitaCrearDto, Cita>();
        CreateMap<CitaActualizarDto, Cita>();
    }
}
