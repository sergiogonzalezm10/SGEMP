using System;

namespace Unidad5Ejercicio2.Model.Entities
{
    public class clsPersona
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }

        public int Edad
        {
            get
            {
                var today = DateTime.Today;
                var edad = today.Year - FechaNacimiento.Year;
                if (FechaNacimiento > today.AddYears(-edad)) edad--;
                return edad < 0 ? 0 : edad;
            }
        }

        public clsPersona() { }

        public clsPersona(string nombre, string apellidos, DateTime fechaNacimiento)
        {
            Nombre = nombre;
            Apellidos = apellidos;
            FechaNacimiento = fechaNacimiento;
        }

        public override string ToString() => $"{Nombre} {Apellidos} ({Edad} años)";
    }
}
