namespace StaffManager.Api.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? Foto { get; set; }
        public int? FuncionarioId { get; set; }
    }
}