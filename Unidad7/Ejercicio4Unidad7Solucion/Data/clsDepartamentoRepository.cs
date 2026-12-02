using Domain.Entities;

namespace Data
{
    public static class clsDepartamentoRepository
    {
        private static readonly List<clsDepartamento> departamentos =
        [
            new clsDepartamento(1, "Recursos Humanos"),
            new clsDepartamento(2, "Contabilidad"),
            new clsDepartamento(3, "Informática"),
            new clsDepartamento(4, "Marketing")
        ];

        public static List<clsDepartamento> ObtenerDepartamentos()
        {
            return departamentos;
        }

        public static clsDepartamento? ObtenerDepartamentoPorId(int idDepartamento)
        {
            return departamentos.FirstOrDefault(d => d.IdDepartamento == idDepartamento);
        }
    }
}
