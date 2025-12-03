namespace StaffManager.Api.DTOs
{
    public class FuncionarioListDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Email { get; set; }
        public string? CargoNome { get; set; }
        public string? DepartamentoNome { get; set; }
        public DateTime? DataAdmissao { get; set; }
        public string? Status { get; set; }
    }
}