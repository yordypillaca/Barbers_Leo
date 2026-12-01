namespace BarbersLeo.Entidades.Dtos;

public class EstilistaDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Especialidad { get; set; } = null!;

    public string? Imagen { get; set; }

    public string Correo { get; set; } = null!;

    public List<HorarioDto> Horarios { get; set; } = [];
}
