using Unidad7RetoSinIA.Models;

namespace Unidad7RetoSinIA.Models.Data
{
    public static class ReservaRepository
    {
        private static readonly List<Reserva> reservas = new()
        {
            new Reserva { Id = 1001, NombreCliente = "Laura García López", NumeroNoches = 3, TipoHabitacionId = 1, Estado = "Confirmada" },
            new Reserva { Id = 1002, NombreCliente = "Javier Martín Ruiz", NumeroNoches = 2, TipoHabitacionId = 2, Estado = "Pendiente" },
            new Reserva { Id = 1003, NombreCliente = "Marta Sánchez Díaz", NumeroNoches = 5, TipoHabitacionId = 3, Estado = "Confirmada" },
            new Reserva { Id = 1004, NombreCliente = "Pablo Fernández Gil", NumeroNoches = 1, TipoHabitacionId = 1, Estado = "Cancelada" },
            new Reserva { Id = 1005, NombreCliente = "Elena Torres Molina", NumeroNoches = 4, TipoHabitacionId = 2, Estado = "Confirmada" },
            new Reserva { Id = 1006, NombreCliente = "Diego Navarro Sanz", NumeroNoches = 7, TipoHabitacionId = 3, Estado = "Pendiente" }
        };

        private static readonly Dictionary<int, string> tiposHabitacion = new()
        {
            { 1, "Individual" },
            { 2, "Doble" },
            { 3, "Suite" }
        };

        public static List<Reserva> ObtenerReservas()
        {
            return reservas;
        }

        public static Reserva? ObtenerReservaPorId(int id)
        {
            return reservas.FirstOrDefault(reserva => reserva.Id == id);
        }

        public static Dictionary<int, string> ObtenerTiposHabitacion()
        {
            return tiposHabitacion;
        }

        public static string ObtenerNombreTipoHabitacion(int tipoHabitacionId)
        {
            return tiposHabitacion.TryGetValue(tipoHabitacionId, out var nombre)
                ? nombre
                : "Desconocido";
        }
    }
}
