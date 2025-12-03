namespace StaffManager.Api.DTOs
{
    public class LoginRequestDto
    {
        // O C# vai traduzir 'email' e 'password' para snake_case
        // por causa da configuração no Program.cs
        public string Email { get; set; }
        public string Password { get; set; }
    }
}