namespace StaffManager.Core.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? FotoPerfil { get; set; } // '?' permite que seja nulo

        // Relacionamento com Role (Um Usuário tem uma Role)
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }

        // Relacionamento com Funcionario (Um Usuário PODE ser um Funcionário)
        public int? FuncionarioId { get; set; } // '?' permite que seja nulo
        public virtual Funcionario? Funcionario { get; set; }
    }
}