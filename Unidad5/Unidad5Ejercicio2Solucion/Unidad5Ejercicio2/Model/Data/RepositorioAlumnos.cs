using System;
using Unidad5Ejercicio2.Model.Entities;

namespace Unidad5Ejercicio2.Model.Data
{
    public class RepositorioAlumnos
    {
        public clsAlumno[] Alumnos { get; } =
        {
            new clsAlumno { Nombre = "Ana", Apellidos = "García López", Curso = "2º DAM", NumeroExpediente = 2026001 },
            new clsAlumno { Nombre = "Luis", Apellidos = "Martín Pérez", Curso = "2º DAM", NumeroExpediente = 2026002 },
            new clsAlumno { Nombre = "María", Apellidos = "López García", Curso = "2º DAM", NumeroExpediente = 2026003 }
        };
    }
}