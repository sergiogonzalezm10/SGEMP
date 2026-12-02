using Application.DTOs;
using Application.UseCases.Interfaces;

namespace Application.UseCases.Clases;

public sealed class GetMisionesYDetallesUseCase : IGetMisionesYDetalles
{
    private readonly IGetMisionesUseCase _getMisiones;
    private readonly IGetMisionPorIdUseCase _getMisionPorId;

    public GetMisionesYDetallesUseCase(
        IGetMisionesUseCase getMisiones,
        IGetMisionPorIdUseCase getMisionPorId)
    {
        _getMisiones = getMisiones;
        _getMisionPorId = getMisionPorId;
    }

    public MisionesDTO Execute(int? id)
    {
        var misiones = _getMisiones.Execute();
        var esDescanso = misiones.Count == 0;

        return new MisionesDTO
        {
            ListadoMisiones = misiones,
            MisionSeleccionada = !esDescanso && id.HasValue
                ? _getMisionPorId.Execute(id.Value)
                : null,
            EsDescanso = esDescanso
        };
    }
}
