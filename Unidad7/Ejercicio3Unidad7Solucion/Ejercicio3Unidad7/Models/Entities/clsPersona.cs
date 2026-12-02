namespace Ejercicio3Unidad7.Models.Entities
{
    public class clsPersona
    {

        public int Id { get; }
        public string Nombre { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public int Edad { get; set; }
    }
}
