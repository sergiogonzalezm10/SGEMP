using System;
using System.Globalization;
using System.Runtime.InteropServices;

class Program
{
    static void Main()
    {
        var ci = new CultureInfo("es-ES");
        DateTime ahora = DateTime.Now;

        string linea = new string('=', 49);

        Console.WriteLine(linea + " ");
        Console.WriteLine("INFORME DEL SISTEMA " + linea + " \n");

        // FECHA Y HORA
        Console.WriteLine("FECHA Y HORA");
        Console.WriteLine(" ------------ ");
        Console.WriteLine($"Fecha: {ahora.ToString("dddd, d 'de' MMMM 'de' yyyy", ci)}");
        Console.WriteLine($"Hora: {ahora.ToString("HH:mm:ss")}");
        Console.WriteLine($"Día de la semana: {ahora.ToString("dddd", ci)}");
        Console.WriteLine($"Día del año: {ahora.DayOfYear}");

        // Semana del año (ISO-like): usar regla FirstFourDayWeek y lunes como primer día
        var cal = ci.Calendar;
        int semana = cal.GetWeekOfYear(ahora, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        Console.WriteLine($"Semana del año: {semana}\n");

        // FECHA DE EJECUCIÓN
        Console.WriteLine("FECHA DE EJECUCIÓN ");
        Console.WriteLine("------------------");
        Console.WriteLine($"Fecha actual: {ahora.ToString("dd/MM/yyyy", ci)}");
        Console.WriteLine($"Hace 30 días era: {ahora.AddDays(-30).ToString("dd/MM/yyyy", ci)}");
        Console.WriteLine($"Dentro de 30 días será: {ahora.AddDays(30).ToString("dd/MM/yyyy", ci)}\n");

        // SISTEMA
        Console.WriteLine("SISTEMA");
        Console.WriteLine("------- ");

        string osDesc = RuntimeInformation.OSDescription?.Trim() ?? Environment.OSVersion.ToString();
        string arch = Environment.Is64BitOperatingSystem ? "x64" : "x86";
        Console.WriteLine($"Sistema operativo: {osDesc} Arquitectura: {arch}");
        Console.WriteLine($"Nombre del equipo: {Environment.MachineName}");
        Console.WriteLine($"Directorio actual: {Environment.CurrentDirectory}\n");

        Console.WriteLine(" " + linea + " \n");

        // Mantener la consola abierta hasta pulsar una tecla
        Console.WriteLine("Pulse una tecla para salir...");
        Console.ReadKey();
    }
}
