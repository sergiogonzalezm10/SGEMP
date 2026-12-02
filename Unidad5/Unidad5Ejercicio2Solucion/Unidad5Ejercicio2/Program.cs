using System;
using Unidad5Ejercicio2;
using Unidad5Ejercicio2.Model.Data;
using Unidad5Ejercicio2.Model.Entities;

var alumnosData = new RepositorioPersonas();
alumnosData.CargarAlumnosIniciales();

bool salir = false;
while (!salir)
{
    Console.Clear();
    Console.WriteLine("Gestor de alumnos\n");
    Console.WriteLine("1. Mostrar listado");
    Console.WriteLine("2. Añadir alumno");
    Console.WriteLine("3. Eliminar alumno por índice");
    Console.WriteLine("4. Buscar alumno por nombre/apellidos");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");
    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.WriteLine("\nListado de alumnos:");
            var lista = alumnosData.Alumnos;
            if (lista.Count == 0)
            {
                Console.WriteLine("(No hay alumnos)");
            }
            else
            {
                for (int i = 0; i < lista.Count; i++)
                {
                    Console.WriteLine($"{i}. {lista[i]}");
                }
            }
            Console.WriteLine("\nPulsa una tecla para continuar...");
            Console.ReadKey();
            break;

        case "2":
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? string.Empty;
            Console.Write("Apellidos: ");
            var apellidos = Console.ReadLine() ?? string.Empty;
            Console.Write("Fecha de nacimiento (yyyy-MM-dd): ");
            var fechaText = Console.ReadLine() ?? string.Empty;
            if (!DateTime.TryParse(fechaText, out var fecha))
            {
                Console.WriteLine("Fecha no válida. Se usará la fecha actual como valor por defecto.");
                fecha = DateTime.Today;
            }
            alumnosData.Añadir(new clsPersona(nombre, apellidos, fecha));
            Console.WriteLine("Alumno añadido. Pulsa una tecla para continuar...");
            Console.ReadKey();
            break;

        case "3":
            Console.WriteLine("\nListado de alumnos:");
            for (int i = 0; i < alumnosData.Alumnos.Count; i++)
                Console.WriteLine($"{i}. {alumnosData.Alumnos[i]}");
            Console.Write("Índice a eliminar: ");
            var idxText = Console.ReadLine();
            if (int.TryParse(idxText, out var idx) && alumnosData.Eliminar(idx))
            {
                Console.WriteLine("Alumno eliminado.");
            }
            else
            {
                Console.WriteLine("Índice no válido.");
            }
            Console.WriteLine("Pulsa una tecla para continuar...");
            Console.ReadKey();
            break;

        case "4":
            Console.Write("Término de búsqueda: ");
            var term = Console.ReadLine() ?? string.Empty;
            var encontrados = alumnosData.Buscar(term);
            Console.WriteLine($"\nResultados ({encontrados.Count}):");
            foreach (var e in encontrados)
                Console.WriteLine(e);
            Console.WriteLine("\nPulsa una tecla para continuar...");
            Console.ReadKey();
            break;

        case "5":
            salir = true;
            break;

        default:
            Console.WriteLine("Opción no válida. Pulsa una tecla para intentar de nuevo...");
            Console.ReadKey();
            break;
    }
}
