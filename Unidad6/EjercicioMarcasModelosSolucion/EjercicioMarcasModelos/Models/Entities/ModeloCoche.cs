namespace EjercicioMarcasModelos.Models.Entities;

public class ModeloCoche
{
    public int IdModelo { get; }

    public int IdMarca { get; }

    public string NombreModelo { get; set; }

    public int Alto { get; set; }

    public int Ancho { get; set; }

    public string Foto { get; set; }

    // MauiImage convierte los SVG en PNG con el mismo nombre base.
    // Se referencia el PNG generado para que funcione también en Windows.
    public ImageSource FotoSource => ImageSource.FromFile(
        Path.GetExtension(Foto).Equals(".svg", StringComparison.OrdinalIgnoreCase)
            ? $"{Path.GetFileNameWithoutExtension(Foto)}.png"
            : Foto);

    public ModeloCoche(int idModelo, int idMarca, string nombreModelo, int alto, int ancho, string foto)
    {
        IdModelo = idModelo;
        IdMarca = idMarca;
        NombreModelo = nombreModelo;
        Alto = alto;
        Ancho = ancho;
        Foto = foto;
    }

    public override string ToString() => NombreModelo;
}
