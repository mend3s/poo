namespace StaffManager.Core.Models
{
    public class Beneficio
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string TipoBeneficio { get; set; }

        // Propriedade de navegação para a tabela de junção
        public virtual ICollection<FuncionarioBeneficio> FuncionarioBeneficios { get; set; }
    }
}