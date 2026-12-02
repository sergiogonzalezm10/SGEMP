using Application.DTOs;

namespace Application.UseCases.Interfaces;

public interface IGetMisionesYDetalles
{
    MisionesDTO Execute(int? id);
}
