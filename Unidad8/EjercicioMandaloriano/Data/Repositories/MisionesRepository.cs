using Domain.Entities;
using Domain.Interfaces.Repositories;
using Data.DataSources;

namespace Data.Repositories;

public sealed class MisionesRepository : IMisionesRepository
{
    private readonly MisionesDataSource _dataSource;

    public MisionesRepository(MisionesDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public IReadOnlyList<Mision> GetMisiones() => _dataSource.GetMisiones();

    public Mision? GetMisionPorId(int id) =>
        _dataSource.GetMisiones().FirstOrDefault(mision => mision.Id == id);
}

