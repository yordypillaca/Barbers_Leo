namespace BarbersLeo.Entidades;

public partial class Cliente
{
    public int Id { get; set; }

    public string? Documento { get; set; }

    public string Nombre { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public int? UsuarioId { get; set; }

    public virtual Usuario? Usuario { get; set; }

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
