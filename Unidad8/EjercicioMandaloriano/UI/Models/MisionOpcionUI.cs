namespace UI.Models;

public sealed class MisionOpcionUI
{
    public int Id { get; }
    public string Titulo { get; }

    public MisionOpcionUI(int id, string titulo)
    {
        Id = id;
        Titulo = titulo;
    }
}

