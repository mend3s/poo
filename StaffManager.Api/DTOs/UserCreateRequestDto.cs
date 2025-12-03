namespace StaffManager.Api.DTOs
{
    // Define os dados esperados do formulário "Adicionar Novo Usuário"
    public class UserCreateRequestDto
    {
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string RoleNome { get; set; }
    }
}