namespace StaffManager.Core.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        // Propriedade de navegação: Uma Role pode ter muitos Usuários
        public virtual ICollection<Usuario> Usuarios { get; set; }
    }
}