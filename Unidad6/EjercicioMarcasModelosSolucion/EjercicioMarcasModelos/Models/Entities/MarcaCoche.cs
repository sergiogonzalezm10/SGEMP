namespace EjercicioMarcasModelos.Models.Entities;

public class MarcaCoche
{
    public int IdMarca { get; }

    public string NombreMarca { get; set; }

    public MarcaCoche(int idMarca, string nombreMarca)
    {
        IdMarca = idMarca;
        NombreMarca = nombreMarca;
    }

    public override string ToString() => NombreMarca;
}
