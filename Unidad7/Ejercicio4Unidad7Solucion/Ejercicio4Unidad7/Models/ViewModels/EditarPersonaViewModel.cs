using Ejercicio4Unidad7.Models.Entities;

namespace Ejercicio4Unidad7.Models.ViewModels
{
    public class EditarPersonaViewModel
    {
        public clsPersona Persona { get; set; } = new();

        public List<clsDepartamento> Departamentos { get; } = [];
    }
}
