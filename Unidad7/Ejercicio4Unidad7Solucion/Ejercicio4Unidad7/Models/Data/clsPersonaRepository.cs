using Ejercicio4Unidad7.Models.Entities;

namespace Ejercicio4Unidad7.Models.Data
{
    public static class clsPersonaRepository
    {
        private static readonly clsPersona[] personas =
        [
            new clsPersona(1, "Ana", "García López", 25, 1),
            new clsPersona(2, "Luis", "Martínez Pérez", 31, 2),
            new clsPersona(3, "Marta", "Sánchez Ruiz", 28, 3),
            new clsPersona(4, "Jorge", "Gómez Díaz", 35, 4)
        ];

        public static List<clsPersona> ObtenerPersonas()
        {
            return personas.ToList();
        }

        public static clsPersona ObtenerPersona(int posicion)
        {
            return personas[posicion];
        }

        public static int ObtenerCantidadPersonas()
        {
            return personas.Length;
        }
    }
}
