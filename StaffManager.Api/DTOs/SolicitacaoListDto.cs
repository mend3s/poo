namespace StaffManager.Api.DTOs
{
    public class SolicitacaoListDto
    {
        public int Id { get; set; }
        public int FuncionarioId { get; set; } // O script.js usa isso para a lógica de 'cancelar'
        public string FuncionarioNome { get; set; }
        public string TipoAusenciaNome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public decimal DiasSolicitados { get; set; }
        public string Status { get; set; }
        public string? GestorNome { get; set; }
        public string? JustificativaGestor { get; set; }
    }
}