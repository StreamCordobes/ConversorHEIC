using ImageMagick;
using System.IO;


//directorio en donde están las fotos (las tomamos por defecto)
string direcotorioActual = AppDomain.CurrentDomain.BaseDirectory;
string[] archivosHEIC = Directory.GetFiles(direcotorioActual, "*.heic", SearchOption.TopDirectoryOnly)
        .Concat(Directory.GetFiles(direcotorioActual, "*.heif", SearchOption.TopDirectoryOnly))
        .ToArray();

if (archivosHEIC.Length == 0)
{
    Console.WriteLine("No se encontraron archivos HECI/HEIF");
    Console.WriteLine("Presiona cualquier tecla para salir...");
    Console.ReadKey();
    return;
}

Console.WriteLine($"Se encontraron {archivosHEIC.Length}");

int contadorExitoso = 0;
int contadorFallido = 0;

foreach(string rutaHeic in archivosHEIC)
{
    string nombreArchivo = Path.GetFileNameWithoutExtension(rutaHeic);
    string rutaJPG = Path.Combine(direcotorioActual, nombreArchivo + ".jpg");

    try
    {
        using (var imagen = new MagickImage(rutaHeic))
        {
            imagen.Format = MagickFormat.Jpg;
            imagen.Quality = 100;
            imagen.Write(rutaJPG);
        }
        Console.WriteLine($"Conversion: {nombreArchivo}.heic a {nombreArchivo}.jpg");
        contadorExitoso++;
    }
    catch (Exception ex) 
    {
        Console.WriteLine($"Error al convertir {nombreArchivo}.heic: {ex.Message}");
        contadorFallido++;
    }
}

Console.WriteLine("---FIN CONVERSION---");
Console.WriteLine($"Exitos: {contadorExitoso}, Fallos: {contadorFallido}");
Console.WriteLine("Presione cualquier tecla para salir");
Console.ReadKey();