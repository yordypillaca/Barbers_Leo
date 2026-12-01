using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class ServicioCrearDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 40 caracteres.")]
    public string Nombre { get; set; } = null!;

    [StringLength(240, ErrorMessage = "La descripción no puede superar 240 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "1", "500", ErrorMessage = "El precio debe estar entre 1 y 500.")]
    public decimal Precio { get; set; }

    [Range(10, 240, ErrorMessage = "La duración debe estar entre 10 y 240 minutos.")]
    public int DuracionMinutos { get; set; }

    public bool Activo { get; set; } = true;
}
