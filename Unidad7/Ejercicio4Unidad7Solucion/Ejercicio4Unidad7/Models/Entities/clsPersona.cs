namespace Ejercicio4Unidad7.Models.Entities
{
    public class clsPersona
    {
        public int Id { get; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public int Edad { get; set; }
        public int IdDepartamento { get; set; }

        public clsPersona()
        {
        }

        public clsPersona(int id, string nombre, string apellidos, int edad, int idDepartamento)
        {
            Id = id;
            Nombre = nombre;
            Apellidos = apellidos;
            Edad = edad;
            IdDepartamento = idDepartamento;
        }
    }
}
