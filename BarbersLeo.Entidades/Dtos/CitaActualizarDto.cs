using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

public class CitaActualizarDto
{
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El estilista es obligatorio.")]
    public int EstilistaId { get; set; }

    [FechaCita]
    public DateTime FechaHora { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El servicio es obligatorio.")]
    public int ServicioId { get; set; }
}
