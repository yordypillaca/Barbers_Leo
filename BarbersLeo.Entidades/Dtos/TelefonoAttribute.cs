using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BarbersLeo.Entidades.Dtos;

[AttributeUsage(AttributeTargets.Property)]
public sealed class TelefonoAttribute : ValidationAttribute
{
    private static readonly Regex Formato = new(
        @"^\+(593 \d{9}|591 \d{8}|57 \d{10}|56 \d{9}|54 \d{10}|52 \d{10}|51 \d{9}|34 \d{9}|1 \d{10})$",
        RegexOptions.CultureInvariant);

    public TelefonoAttribute()
    {
        ErrorMessage = "El teléfono no corresponde a la cantidad de números del país.";
    }

    public override bool IsValid(object? value)
    {
        return value is string texto && Formato.IsMatch(texto);
    }
}
