using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class EspecialidadActualizarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 40 caracteres.")]
    public string Nombre { get; set; } = null!;
}
