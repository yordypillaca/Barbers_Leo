namespace BarbersLeo.Entidades;

public partial class Cita
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public int EstilistaId { get; set; }

    public DateTime FechaHora { get; set; }

    public int ServicioId { get; set; }

    public decimal Precio { get; set; }

    public int DuracionMinutos { get; set; }

    public string Estado { get; set; } = null!;

    public string Pago { get; set; } = null!;

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Estilista Estilista { get; set; } = null!;

    public virtual Servicio Servicio { get; set; } = null!;
}
