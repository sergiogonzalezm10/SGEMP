using Ejercicio3Unidad7.Models.Entities;

namespace Ejercicio3Unidad7.Models.Data
{
    public static class clsPersonaRepository
    {
        private static readonly clsPersona[] personas =
        [
            new clsPersona { Nombre = "Ana", Apellidos = "García López", Edad = 25 },
            new clsPersona { Nombre = "Luis", Apellidos = "Martínez Pérez", Edad = 31 },
            new clsPersona { Nombre = "Marta", Apellidos = "Sánchez Ruiz", Edad = 28 },
            new clsPersona { Nombre = "Jorge", Apellidos = "Gómez Díaz", Edad = 35 }
        ];

        public static List<clsPersona> ObtenerPersonas()
        {
            return personas.ToList();
        }

        public static clsPersona ObtenerPersona(int posicion)
        {
            return personas[posicion];
        }
    }
}
