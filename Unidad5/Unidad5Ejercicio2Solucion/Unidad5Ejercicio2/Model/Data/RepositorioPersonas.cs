using System;
using System.Collections.Generic;
using Unidad5Ejercicio2.Model.Entities;

namespace Unidad5Ejercicio2.Model.Data
{
    public class RepositorioPersonas
    {
        private readonly List<clsPersona> _alumnos = new();

        public IReadOnlyList<clsPersona> Alumnos => _alumnos.AsReadOnly();

        public void CargarAlumnosIniciales()
        {
            _alumnos.Clear();
            _alumnos.AddRange(new[]
            {
                new clsPersona("Ana", "García", new DateTime(2006, 3, 15)),
                new clsPersona("Luis", "Martínez", new DateTime(2005, 7, 22)),
                new clsPersona("María", "López", new DateTime(2006, 11, 2)),
                new clsPersona("Carlos", "Pérez", new DateTime(2005, 1, 30)),
                new clsPersona("Lucía", "Santos", new DateTime(2007, 4, 9)),
                new clsPersona("Javier", "Ruiz", new DateTime(2006, 9, 18)),
                new clsPersona("Elena", "Torres", new DateTime(2005, 12, 5)),
                new clsPersona("Diego", "Ramírez", new DateTime(2006, 6, 27)),
                new clsPersona("Sara", "Vega", new DateTime(2007, 2, 14)),
                new clsPersona("Miguel", "Herrera", new DateTime(2005, 8, 3))
            });
        }

        public void Añadir(clsPersona alumno)
        {
            _alumnos.Add(alumno);
        }

        public bool Eliminar(int indice)
        {
            if (indice < 0 || indice >= _alumnos.Count)
                return false;

            _alumnos.RemoveAt(indice);
            return true;
        }

        public List<clsPersona> Buscar(string texto)
        {
            return _alumnos.FindAll(alumno =>
                alumno.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                alumno.Apellidos.Contains(texto, StringComparison.OrdinalIgnoreCase));
        }
    }
}
