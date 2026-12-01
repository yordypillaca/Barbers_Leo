using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class RegistroDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [Telefono]
    public string Telefono { get; set; } = null!;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(120)]
    public string Correo { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres.")]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).{6,100}$", ErrorMessage = "La contraseña debe tener al menos 6 caracteres, una mayúscula y un número.")]
    public string Clave { get; set; } = null!;
}
