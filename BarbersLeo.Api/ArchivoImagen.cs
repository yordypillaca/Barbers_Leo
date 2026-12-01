using BarbersLeo.Negocio;

namespace BarbersLeo.Api;

public static class ArchivoImagen
{
    public static async Task<string> GuardarAsync(IFormFile? archivo, IWebHostEnvironment entorno)
    {
        if (archivo == null || archivo.Length == 0)
            throw new ReglaNegocioException("Selecciona una imagen.");

        if (archivo.Length > 2 * 1024 * 1024)
            throw new ReglaNegocioException("La imagen no puede superar 2 MB.");

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".webp")
            throw new ReglaNegocioException("La imagen debe ser JPG, PNG o WEBP.");

        var carpeta = Path.Combine(entorno.ContentRootPath, "imagenes");
        Directory.CreateDirectory(carpeta);
        var nombre = $"{Guid.NewGuid():N}{extension}";
        await using var destino = File.Create(Path.Combine(carpeta, nombre));
        await archivo.CopyToAsync(destino);
        return $"/imagenes/{nombre}";
    }
}
