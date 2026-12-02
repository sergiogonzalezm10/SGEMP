using Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UI.Mappers;
using UI.Models;

namespace UI.Controllers;

public sealed class MisionesController : Controller
{
    private const string MensajeDescanso =
        "Debes descansar y volver a intentarlo a las 8 de la mañana.";

    private readonly IGetMisionesYDetalles _getMisionesYDetalles;

    public MisionesController(IGetMisionesYDetalles getMisionesYDetalles)
    {
        _getMisionesYDetalles = getMisionesYDetalles;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(ConstruirModelo(null));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(int? misionSeleccionadaId)
    {
        return View(ConstruirModelo(misionSeleccionadaId));
    }

    private MisionesUI ConstruirModelo(int? misionSeleccionadaId)
    {
        var resultado = _getMisionesYDetalles.Execute(misionSeleccionadaId);

        return new MisionesUI(
            !resultado.EsDescanso,
            MensajeDescanso,
            resultado.ListadoMisiones.Select(MisionesMapper.ToOpcion).ToList(),
            misionSeleccionadaId,
            MisionesMapper.ToDetalle(resultado.MisionSeleccionada));
    }
}

