namespace UI.Models;

public sealed class MisionDetalleUI
{
    public string Titulo { get; }
    public string Descripcion { get; }
    public string Recompensa { get; }

    public MisionDetalleUI(string titulo, string descripcion, string recompensa)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        Recompensa = recompensa;
    }
}

