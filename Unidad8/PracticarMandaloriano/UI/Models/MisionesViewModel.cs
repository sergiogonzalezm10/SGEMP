using Domain.Entities;

namespace UI.Models
{
    public class MisionesViewModel
    {
        public List<Mision> ListadoMisiones { get; set; } = new List<Mision>();
        public int? MisionSeleccionadaId { get; set; }
        public Mision? MisionSeleccionada { get; set; }
        public bool EsDescanso { get; set; }
        public string MensajeDescanso { get; set; } = string.Empty;
    }
}