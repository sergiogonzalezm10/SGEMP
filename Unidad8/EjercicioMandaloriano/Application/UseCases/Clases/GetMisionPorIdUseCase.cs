using Application.UseCases.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Clases;

public sealed class GetMisionPorIdUseCase : IGetMisionPorIdUseCase
{
    private readonly IMisionesRepository _repositorio;

    public GetMisionPorIdUseCase(IMisionesRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public Mision? Execute(int id)
    {
        return _repositorio.GetMisionPorId(id);
    }
}
