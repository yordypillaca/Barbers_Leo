namespace BarbersLeo.Entidades.Dtos;

public class CitaDto
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public string ClienteNombre { get; set; } = null!;

    public int EstilistaId { get; set; }

    public string EstilistaNombre { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public int ServicioId { get; set; }

    public string Servicio { get; set; } = null!;

    public decimal Precio { get; set; }

    public int DuracionMinutos { get; set; }

    public string Estado { get; set; } = null!;

    public string Pago { get; set; } = null!;
}
