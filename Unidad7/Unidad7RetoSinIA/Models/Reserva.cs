namespace Unidad7RetoSinIA.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public int NumeroNoches { get; set; }
        public int TipoHabitacionId { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
