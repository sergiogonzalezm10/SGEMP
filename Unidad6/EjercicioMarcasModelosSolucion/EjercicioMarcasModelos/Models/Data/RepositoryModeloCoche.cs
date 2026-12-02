using EjercicioMarcasModelos.Models.Entities;

namespace EjercicioMarcasModelos.Models.Data;

public static class RepositoryModeloCoche
{
    private static readonly ModeloCoche[] modelos =
    {
        new(1, 1, "A3", 1425, 1816, "audi_a3.jpg"),
        new(2, 1, "Q5", 1662, 1893, "audi_q5.jpg"),
        new(3, 2, "Focus", 1471, 1825, "ford_focus.jpg"),
        new(4, 2, "Mustang", 1381, 1916, "ford_mustang.jpg"),
        new(5, 3, "Corolla", 1435, 1780, "toyota_corolla.jpg"),
        new(6, 3, "RAV4", 1685, 1855, "toyota_rav4.jpg"),
        new(7, 4, "Golf", 1491, 1789, "volkswagen_golf.svg"),
        new(8, 4, "Tiguan", 1654, 1842, "volkswagen_tiguan.jpg")
    };

    public static ModeloCoche[] getListadoModelosPorMarca(int id_marca)
    {
        return modelos.Where(modelo => modelo.IdMarca == id_marca).ToArray();
    }

    public static ModeloCoche? getModelo(int idModelo)
    {
        return modelos.FirstOrDefault(modelo => modelo.IdModelo == idModelo);
    }
}
