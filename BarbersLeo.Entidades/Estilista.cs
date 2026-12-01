namespace BarbersLeo.Entidades;

public partial class Estilista
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Especialidad { get; set; } = null!;

    public string? Imagen { get; set; }

    public int UsuarioId { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
