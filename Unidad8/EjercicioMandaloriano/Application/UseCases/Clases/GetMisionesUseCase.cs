using Application.UseCases.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Clases;

public sealed class GetMisionesUseCase : IGetMisionesUseCase
{
    private readonly IMisionesRepository _repositorio;
    private readonly Func<DateTime> _now;

    public GetMisionesUseCase(IMisionesRepository repositorio)
        : this(repositorio, () => DateTime.Now)
    {
    }

    public GetMisionesUseCase(IMisionesRepository repositorio, Func<DateTime> now)
    {
        _repositorio = repositorio;
        _now = now;
    }

    public IReadOnlyList<Mision> Execute()
    {
        return _now().Hour < 8 ? [] : _repositorio.GetMisiones();
    }
}
