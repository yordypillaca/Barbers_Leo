namespace BarbersLeo.Entidades;

public partial class Horario
{
    public int Id { get; set; }

    public int EstilistaId { get; set; }

    public int DiaSemana { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public virtual Estilista Estilista { get; set; } = null!;
}
