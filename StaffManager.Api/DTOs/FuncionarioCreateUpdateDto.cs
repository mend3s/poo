namespace StaffManager.Api.DTOs
{
    // Este DTO robusto recebe todos os dados do formulário do modal
    public class FuncionarioCreateUpdateDto
    {
        // 'id' não está aqui porque virá pela URL na edição
        public string Nome { get; set; }
        public string? Status { get; set; }
        public DateTime? DataAdmissao { get; set; }
        public int? DepartamentoId { get; set; }
        public int? CargoId { get; set; }
        public int? SenioridadeId { get; set; }
        public decimal? Salario { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Cep { get; set; }
        public string? Pais { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Genero { get; set; }
        public string? Nacionalidade { get; set; }
        public string? NumeroIdentificacao { get; set; }
        public int? BancoId { get; set; }
        public string? Agencia { get; set; }
        public string? Conta { get; set; }
        public string? TipoContrato { get; set; }
        public string? JornadaTrabalho { get; set; }
        public string? Observacoes { get; set; }

        // Recebe a lista de IDs de benefícios
        public List<int> Beneficios { get; set; } = new List<int>();
    }
}