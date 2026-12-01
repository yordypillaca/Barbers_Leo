namespace BarbersLeo.Entidades;

public partial class Servicio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public string? Imagen { get; set; }

    public int DuracionMinutos { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
