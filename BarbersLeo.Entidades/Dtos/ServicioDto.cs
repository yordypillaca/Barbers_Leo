namespace BarbersLeo.Entidades.Dtos;

public class ServicioDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public string? Imagen { get; set; }

    public int DuracionMinutos { get; set; }

    public bool Activo { get; set; }
}
