namespace Unidad5Ejercicio2.Model.Entities
{
    public class clsAlumno : clsPersona
    {
        public string Curso { get; set; } = string.Empty;
        public int NumeroExpediente { get; set; }
    }
}