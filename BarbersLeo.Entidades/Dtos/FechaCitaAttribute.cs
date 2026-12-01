using System.ComponentModel.DataAnnotations;

namespace BarbersLeo.Entidades.Dtos;

[AttributeUsage(AttributeTargets.Property)]
public sealed class FechaCitaAttribute : ValidationAttribute
{
    public FechaCitaAttribute()
    {
        ErrorMessage = "La cita debe tener fecha y hora, y no puede ser anterior a este momento.";
    }

    public override bool IsValid(object? value)
    {
        if (value is not DateTime fecha || fecha == default)
            return false;

        return fecha >= DateTime.Now.AddMinutes(-1);
    }
}
