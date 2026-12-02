using Application.Interfaces.Misiones;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class MisionesController : Controller
    {
        private readonly IGetMisionesUseCase _getMisionesUseCase;
        private readonly IGetMisionPorIdUseCase _getMisionPorIdUseCase;

        public MisionesController(
            IGetMisionesUseCase getMisionesUseCase,
            IGetMisionPorIdUseCase getMisionPorIdUseCase)
        {
            _getMisionesUseCase = getMisionesUseCase;
            _getMisionPorIdUseCase = getMisionPorIdUseCase;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(ConstruirViewModel(null));
        }

        [HttpPost]
        public IActionResult Index(MisionesViewModel model)
        {
            return View(ConstruirViewModel(model.MisionSeleccionadaId));
        }

        private MisionesViewModel ConstruirViewModel(int? misionSeleccionadaId)
        {
            var misiones = _getMisionesUseCase.Execute();

            // Si el caso de uso devuelve la lista vacía, estamos en horario de descanso
            if (misiones.Count == 0)
            {
                return new MisionesViewModel
                {
                    EsDescanso = true,
                    MensajeDescanso = "Es más de medianoche, Mando. Debes descansar y volver a intentarlo a las 8 de la mañana."
                };
            }

            return new MisionesViewModel
            {
                ListadoMisiones = misiones,
                MisionSeleccionadaId = misionSeleccionadaId,
                MisionSeleccionada = misionSeleccionadaId.HasValue
                    ? _getMisionPorIdUseCase.Execute(misionSeleccionadaId.Value)
                    : null,
                EsDescanso = false
            };
        }
    }
}