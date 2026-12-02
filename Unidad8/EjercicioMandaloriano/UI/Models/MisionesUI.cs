namespace UI.Models;

public sealed class MisionesUI
{
    public bool PuedeVerMisiones { get; }
    public string MensajeDescanso { get; }
    public IReadOnlyList<MisionOpcionUI> Misiones { get; }
    public int? MisionSeleccionadaId { get; set; }
    public MisionDetalleUI? Detalle { get; }

    public MisionesUI(
        bool puedeVerMisiones,
        string mensajeDescanso,
        IReadOnlyList<MisionOpcionUI> misiones,
        int? misionSeleccionadaId,
        MisionDetalleUI? detalle)
    {
        PuedeVerMisiones = puedeVerMisiones;
        MensajeDescanso = mensajeDescanso;
        Misiones = misiones;
        MisionSeleccionadaId = misionSeleccionadaId;
        Detalle = detalle;
    }
}

