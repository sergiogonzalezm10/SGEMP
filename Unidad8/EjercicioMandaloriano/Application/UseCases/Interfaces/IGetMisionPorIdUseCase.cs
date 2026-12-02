using Domain.Entities;

namespace Application.UseCases.Interfaces;

public interface IGetMisionPorIdUseCase
{
    Mision? Execute(int id);
}
