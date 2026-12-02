using Domain.Entities;

namespace Domain.Interfaces.Repositories;

public interface IMisionesRepository
{
    IReadOnlyList<Mision> GetMisiones();
    Mision? GetMisionPorId(int id);
}
