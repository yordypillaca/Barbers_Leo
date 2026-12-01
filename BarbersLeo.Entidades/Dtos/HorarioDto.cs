using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class HorarioDto
{
    [Range(1, 7, ErrorMessage = "El día debe estar entre 1 (lunes) y 7 (domingo).")]
    public int DiaSemana { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }
}
