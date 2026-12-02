using Domain.Entities;

namespace Application.DTOs;

public sealed class MisionesDTO
{
    public Mision? MisionSeleccionada { get; init; }
    public IReadOnlyList<Mision> ListadoMisiones { get; init; } = [];
    public bool EsDescanso { get; init; }
}
