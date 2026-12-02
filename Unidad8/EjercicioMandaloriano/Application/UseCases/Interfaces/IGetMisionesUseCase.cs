using Domain.Entities;

namespace Application.UseCases.Interfaces;

public interface IGetMisionesUseCase
{
    IReadOnlyList<Mision> Execute();
}
