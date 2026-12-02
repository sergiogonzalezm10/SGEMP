using Unidad5Ejercicio2.Model.Data;
using Unidad5Ejercicio2.Model.Entities;

namespace Unidad5Ejercicio2
{
    public static class Program2
    {
        public static void Main()
        {
            var repositorio = new RepositorioAlumnos();


            Console.WriteLine("Sistemas de Gestión Empresarial Ciclo D.A.M.");
            Console.WriteLine("I.E.S. Nervión (Sevilla) Profesor: Fernando Galiana");
            Console.WriteLine("========================================");
            Console.WriteLine("ALUMNOS");
            Console.WriteLine("========================================");

            foreach (var alumno in repositorio.Alumnos)
            {
                Console.WriteLine($"Expediente: {alumno.NumeroExpediente}");
                Console.WriteLine($"Nombre: {alumno.Nombre} {alumno.Apellidos}");
                Console.WriteLine($"Curso: {alumno.Curso}");
                Console.WriteLine("----------------------------------------");
            }
        }
    }
}                           