namespace StaffManager.Api.DTOs
{
    public class SolicitacaoCreateDto
    {
        // O anexo é ignorado por enquanto, assim como no Python
        public int FuncionarioId { get; set; }
        public int TipoAusenciaId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string? MotivoSolicitante { get; set; }
    }
}