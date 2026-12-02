using Ejercicio2Unidad7.Models.Entities;

namespace Ejercicio2Unidad7.Models.Data;

public static class clsPersonaRepository
{
    public static List<clsPersona> ObtenerPersonas()
    {
        return new List<clsPersona>
        {
            new clsPersona { Nombre = "Ana", Apellidos = "García López", Edad = 28 },
            new clsPersona { Nombre = "Carlos", Apellidos = "Martínez Ruiz", Edad = 35 },
            new clsPersona { Nombre = "Laura", Apellidos = "Sánchez Martín", Edad = 22 },
            new clsPersona { Nombre = "Miguel", Apellidos = "Fernández Díaz", Edad = 41 },
            new clsPersona { Nombre = "Sofía", Apellidos = "Pérez González", Edad = 30 },
            new clsPersona { Nombre = "Javier", Apellidos = "López Navarro", Edad = 26 }
        };
    }
}
