using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class EstilistaCrearDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "La especialidad debe tener entre 2 y 40 caracteres.")]
    public string Especialidad { get; set; } = null!;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(120)]
    public string Correo { get; set; } = null!;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La clave debe tener entre 6 y 100 caracteres.")]
    public string Clave { get; set; } = null!;

    public List<HorarioDto> Horarios { get; set; } = [];
}
