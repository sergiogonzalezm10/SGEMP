namespace Domain.Entities
{
    public class clsDepartamento
    {
        public int IdDepartamento { get; }
        public string NombreDepartamento { get; set; } = string.Empty;

        public clsDepartamento()
        {
        }

        public clsDepartamento(int idDepartamento, string nombreDepartamento)
        {
            IdDepartamento = idDepartamento;
            NombreDepartamento = nombreDepartamento;
        }
    }
}
