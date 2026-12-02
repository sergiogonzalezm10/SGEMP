using Domain.Entities;
using UI.Models;

namespace UI.Mappers;

public static class MisionesMapper
{
    public static MisionOpcionUI ToOpcion(Mision mision) =>
        new(mision.Id, mision.Titulo);

    public static MisionDetalleUI? ToDetalle(Mision? mision)
    {
        if (mision is null)
        {
            return null;
        }

        return new MisionDetalleUI(
            mision.Titulo,
            mision.Descripcion,
            $"{mision.Recompensa} créditos");
    }
}

