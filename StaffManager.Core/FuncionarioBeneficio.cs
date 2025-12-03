namespace StaffManager.Core.Models
{
    // Esta classe representa a tabela de junção 'funcionario_beneficios'
    public class FuncionarioBeneficio
    {
        public int FuncionarioId { get; set; }
        public virtual Funcionario Funcionario { get; set; }

        public int BeneficioId { get; set; }
        public virtual Beneficio Beneficio { get; set; }
    }
}