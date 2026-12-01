namespace BarbersLeo.Entidades.Dtos;

public class ResumenDiaDto
{
    public DateOnly Fecha { get; set; }

    public int Cantidad { get; set; }

    public decimal Cobrado { get; set; }
}
