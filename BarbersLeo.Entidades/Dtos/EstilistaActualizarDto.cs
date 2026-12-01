using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class EstilistaActualizarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "La especialidad debe tener entre 2 y 40 caracteres.")]
    public string Especialidad { get; set; } = null!;

    public List<HorarioDto> Horarios { get; set; } = [];
}
