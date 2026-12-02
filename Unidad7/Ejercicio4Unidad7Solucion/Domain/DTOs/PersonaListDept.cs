using Domain.Entities;

namespace Domain.DTOs
{
    public class PersonaListDept
    {
        public clsPersona Persona { get; set; } = new();

        public List<clsDepartamento> Departamentos { get; } = [];
    }
}
