using EjercicioMarcasModelos.Models.Entities;

namespace EjercicioMarcasModelos.Models.Data;

public static class RepositoryMarcaCoche
{
    private static readonly MarcaCoche[] marcas =
    {
        new(1, "Audi"),
        new(2, "Ford"),
        new(3, "Toyota"),
        new(4, "Volkswagen")
    };

    public static MarcaCoche[] getListadoCompletoMarcaCoche()
    {
        return marcas.ToArray();
    }
}
